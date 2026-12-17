using MewgenicsCatalog.Models;

namespace MewgenicsCatalog.Services;

public interface ICatService
{
    Task<PagedResult<Cat>> GetCatsAsync(string? search, int page, int pageSize);
    Task<Cat?> GetByIdAsync(int id);
    Task<CatEditViewModel?> GetEditModelAsync(int id);
    Task CreateAsync(CatEditViewModel model);
    Task<bool> UpdateAsync(CatEditViewModel model);
    Task<bool> DeleteAsync(int id);
    Task<(byte[] Data, string ContentType)?> GetImageAsync(int id);
    string? ValidatePhoto(IFormFile? photo);
}
