using CatProjectData;
using CatProjectData.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CatProjectWeb.Controllers
{
    public class CatController : Controller
    {
        private readonly CatContext context;
        public CatController(CatContext _context)
        {
            context = _context;
        }
        public async Task<IActionResult> Index()
        {
            var cats = await context.Cats
                .ToListAsync();

            foreach (var cat in cats)
            {
                cat.Breed = await context.Breeds
                                .FirstOrDefaultAsync(f => f.Id == cat.BreedId);
            }

            return View(cats);
        }
        public IActionResult Create()
        {
            ViewBag.Breeds = new SelectList(context.Breeds, "Id", "Title");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Cat model)
        {

            context.Cats.Add(model);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var cat = await context.Cats.FindAsync(id);
            ViewBag.Breeds = new SelectList(context.Breeds, "Id", "Title");
            return View(cat);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Cat model)
        {
            context.Cats.Update(model);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(Guid id)
        {
            var cat = await context.Cats.FindAsync(id);
            context.Cats.Remove(cat);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}
