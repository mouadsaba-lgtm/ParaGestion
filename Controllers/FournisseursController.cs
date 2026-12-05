using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;

namespace ParaGestion.Controllers
{
    [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.GestionnaireStock}")]
    public class FournisseursController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FournisseursController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Fournisseurs.Include(f => f.Commandes).OrderBy(f => f.Entreprise).ToListAsync());

        public IActionResult Create() => View(new Fournisseur());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fournisseur fournisseur)
        {
            if (!ModelState.IsValid) return View(fournisseur);
            _context.Fournisseurs.Add(fournisseur);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Fournisseur enregistré.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var f = await _context.Fournisseurs.FindAsync(id);
            return f == null ? NotFound() : View(f);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Fournisseur fournisseur)
        {
            if (id != fournisseur.Id) return NotFound();
            if (!ModelState.IsValid) return View(fournisseur);
            _context.Update(fournisseur);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Fournisseur mis à jour.";
            return RedirectToAction(nameof(Index));
        }
    }
}
