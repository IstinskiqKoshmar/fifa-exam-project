using FifaApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FifaApp.Web.Controllers;

public class GroupsController(FifaAppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.TopicGroups.Include(x => x.CatalogItems).OrderBy(x => x.Name).ToListAsync());
}
