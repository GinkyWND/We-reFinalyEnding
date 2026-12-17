using Microsoft.EntityFrameworkCore;
using MewgenicsCatalog.Data;
using MewgenicsCatalog.Models;

namespace MewgenicsCatalog.Services;

public class CatService : ICatService
{
    private const long MaxPhotoSizeBytes = 5 * 1024 * 1024; // 5 МБ
    private static readonly string[] AllowedContentTypes =
        { "image/jpeg", "image/png", "image/gif", "image/webp" };

    private readonly ApplicationDbContext _context;

    public CatService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Поиск по части имени без учёта регистра + пагинация
    public async Task<PagedResult<Cat>> GetCatsAsync(string? search, int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        IQueryable<Cat> query = _context.Cats.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Cat>
        {
            Items = items,
            PageNumber = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Cat?> GetByIdAsync(int id)
    {
        return await _context.Cats.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<CatEditViewModel?> GetEditModelAsync(int id)
    {
        var cat = await _context.Cats.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (cat is null) return null;

        return new CatEditViewModel
        {
            Id = cat.Id,
            Name = cat.Name,
            CatClass = cat.CatClass,
            Age = cat.Age,
            Mutations = cat.Mutations,
            Description = cat.Description,
            HasPhoto = cat.ImageData is { Length: > 0 }
        };
    }

    public async Task CreateAsync(CatEditViewModel model)
    {
        var cat = new Cat
        {
            Name = model.Name,
            CatClass = model.CatClass,
            Age = model.Age,
            Mutations = model.Mutations,
            Description = model.Description
        };

        await ApplyPhotoAsync(cat, model.Photo);

        _context.Cats.Add(cat);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(CatEditViewModel model)
    {
        var cat = await _context.Cats.FindAsync(model.Id);
        if (cat is null) return false;

        cat.Name = model.Name;
        cat.CatClass = model.CatClass;
        cat.Age = model.Age;
        cat.Mutations = model.Mutations;
        cat.Description = model.Description;

        // Если новое фото не выбрано — старое остаётся
        await ApplyPhotoAsync(cat, model.Photo);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cat = await _context.Cats.FindAsync(id);
        if (cat is null) return false;

        _context.Cats.Remove(cat);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(byte[] Data, string ContentType)?> GetImageAsync(int id)
    {
        var image = await _context.Cats
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new { c.ImageData, c.ImageContentType })
            .FirstOrDefaultAsync();

        if (image?.ImageData is null) return null;

        return (image.ImageData, image.ImageContentType ?? "image/jpeg");
    }

    public string? ValidatePhoto(IFormFile? photo)
    {
        if (photo is null || photo.Length == 0) return null;

        if (photo.Length > MaxPhotoSizeBytes)
            return "Размер файла не должен превышать 5 МБ";

        if (!AllowedContentTypes.Contains(photo.ContentType))
            return "Допустимы только файлы JPEG, PNG, GIF или WEBP";
            
        return null;
    }

    // Низкоуровневая работа с файлом: читаем IFormFile в byte[]
    private static async Task ApplyPhotoAsync(Cat cat, IFormFile? photo)
    {
        if (photo is null || photo.Length == 0) return;

        using var memoryStream = new MemoryStream();
        await photo.CopyToAsync(memoryStream);

        cat.ImageData = memoryStream.ToArray();
        cat.ImageContentType = photo.ContentType;
    }
}

