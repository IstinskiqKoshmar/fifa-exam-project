using FifaApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FifaApp.Web.Controllers;

public class CategoriesController(FifaAppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.Include(x => x.CatalogItems).OrderBy(x => x.Name).ToListAsync());
}
