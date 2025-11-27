using CatProjectData;
using CatProjectData.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CatProjectWeb.Controllers
{
    public class BreedController : Controller
    {
        private readonly CatContext context;
        public BreedController(CatContext _context)
        {
            context = _context;
        }
        public async Task<IActionResult> Index()
        {
            var breeds = await context.Breeds.ToListAsync();
            return View(breeds);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Breed model)
        {

            context.Breeds.Add(model);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var breed = await context.Breeds.FindAsync(id);
            return View(breed);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Breed model)
        {
            context.Breeds.Update(model);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(Guid id)
        {
            var dep = await context.Breeds.FindAsync(id);
            context.Breeds.Remove(dep);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
