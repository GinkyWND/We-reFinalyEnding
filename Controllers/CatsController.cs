using Microsoft.AspNetCore.Mvc;
using MewgenicsCatalog.Models;
using MewgenicsCatalog.Services;

namespace MewgenicsCatalog.Controllers;

public class CatsController : Controller
{
    private const int PageSize = 6;

    private readonly ICatService _catService;

    public CatsController(ICatService catService)
    {
        _catService = catService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _catService.GetCatsAsync(search, page, PageSize);
        ViewData["Search"] = search;
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var cat = await _catService.GetByIdAsync(id);
        return cat is null ? NotFound() : View(cat);
    }

    public IActionResult Create()
    {
        return View(new CatEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CatEditViewModel model)
    {
        AddPhotoErrors(model);
        if (!ModelState.IsValid) return View(model);

        await _catService.CreateAsync(model);
        TempData["Message"] = "Котик добавлен!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _catService.GetEditModelAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CatEditViewModel model)
    {
        if (id != model.Id) return BadRequest();

        AddPhotoErrors(model);
        if (!ModelState.IsValid) return View(model);

        var updated = await _catService.UpdateAsync(model);
        if (!updated) return NotFound();

        TempData["Message"] = "Изменения сохранены!";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _catService.DeleteAsync(id);
        if (!deleted) return NotFound();

        TempData["Message"] = "Котик удалён";
        return RedirectToAction(nameof(Index));
    }

    // Отдаёт фото из БД
    public async Task<IActionResult> Image(int id)
    {
        var image = await _catService.GetImageAsync(id);
        if (image is null) return NotFound();

        return File(image.Value.Data, image.Value.ContentType);
    }

    private void AddPhotoErrors(CatEditViewModel model)
    {
        var error = _catService.ValidatePhoto(model.Photo);
        if (error is not null)
            ModelState.AddModelError(nameof(model.Photo), error);
    }
}
