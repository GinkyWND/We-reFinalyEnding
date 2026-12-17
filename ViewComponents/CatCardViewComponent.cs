using Microsoft.AspNetCore.Mvc;
using MewgenicsCatalog.Models;

namespace MewgenicsCatalog.ViewComponents;

public class CatCardViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(Cat cat)
    {
        return View(cat);
    }
}
