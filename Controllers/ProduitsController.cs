using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;

namespace ParaGestion.Controllers
{
    [Authorize]
    public class ProduitsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProduitsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? search, int? categorieId, bool inclureArchives = false)
        {
            var query = _context.Produits.Include(p => p.Categorie).AsQueryable();

            if (!inclureArchives)
                query = query.Where(p => !p.EstArchive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(p =>
                    p.Nom.Contains(search) ||
                    p.Reference.Contains(search) ||
                    (p.CodeBarres != null && p.CodeBarres.Contains(search)) ||
                    (p.Marque != null && p.Marque.Contains(search)));
            }

            if (categorieId.HasValue)
                query = query.Where(p => p.CategorieId == categorieId.Value);

            ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom", categorieId);
            ViewBag.Search = search;
            ViewBag.InclureArchives = inclureArchives;

            return View(await query.OrderBy(p => p.Nom).ToListAsync());
        }

        [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.GestionnaireStock}")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom");
            return View(new Produit());
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.GestionnaireStock}")]
        public async Task<IActionResult> Create(Produit produit)
        {
            if (await _context.Produits.AnyAsync(p => p.Reference == produit.Reference))
                ModelState.AddModelError(nameof(produit.Reference), "Cette référence existe déjà (RG01).");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom", produit.CategorieId);
                return View(produit);
            }

            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Produit ajouté au catalogue.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.GestionnaireStock}")]
        public async Task<IActionResult> Edit(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null) return NotFound();

            ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom", produit.CategorieId);
            return View(produit);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.GestionnaireStock}")]
        public async Task<IActionResult> Edit(int id, Produit produit)
        {
            if (id != produit.Id) return NotFound();

            if (await _context.Produits.AnyAsync(p => p.Reference == produit.Reference && p.Id != id))
                ModelState.AddModelError(nameof(produit.Reference), "Cette référence est déjà utilisée.");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom", produit.CategorieId);
                return View(produit);
            }

            _context.Update(produit);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Produit mis à jour.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = RolesUtilisateur.Administrateur)]
        public async Task<IActionResult> Archiver(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null) return NotFound();

            produit.EstArchive = !produit.EstArchive;
            await _context.SaveChangesAsync();
            TempData["Success"] = produit.EstArchive ? "Produit archivé." : "Produit restauré.";
            return RedirectToAction(nameof(Index));
        }
    }
}
