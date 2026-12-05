using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;

namespace ParaGestion.Controllers
{
    [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.GestionnaireStock}")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Categories.Include(c => c.Produits).OrderBy(c => c.Nom).ToListAsync());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Categorie categorie)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(categorie);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Catégorie créée.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = RolesUtilisateur.Administrateur)]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _context.Categories.Include(c => c.Produits).FirstOrDefaultAsync(c => c.Id == id);
            if (cat == null) return NotFound();
            if (cat.Produits.Any())
            {
                TempData["Error"] = "Impossible de supprimer une catégorie contenant des produits.";
                return RedirectToAction(nameof(Index));
            }
            _context.Categories.Remove(cat);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Catégorie supprimée.";
            return RedirectToAction(nameof(Index));
        }
    }
}
