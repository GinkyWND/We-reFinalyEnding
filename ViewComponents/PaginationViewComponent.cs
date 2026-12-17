using Microsoft.AspNetCore.Mvc;
using MewgenicsCatalog.Models;

namespace MewgenicsCatalog.ViewComponents;

public class PaginationViewModel
{
    public PaginationInfo Info { get; set; } = null!;
    public string? Search { get; set; }
}

public class PaginationViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(PaginationInfo info, string? search)
    {
        return View(new PaginationViewModel { Info = info, Search = search });
    }
}
