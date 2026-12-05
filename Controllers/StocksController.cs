using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;

namespace ParaGestion.Controllers
{
    [Authorize]
    public class StocksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public StocksController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            int joursAlerte = _config.GetValue<int>("ParaGestionSettings:JoursAlertePeremption", 30);
            var dateLimite = DateTime.Today.AddDays(joursAlerte);

            ViewBag.AlertesStock = await _context.Produits
                .Include(p => p.Categorie)
                .Where(p => !p.EstArchive && p.QuantiteStock <= p.SeuilMinimal)
                .OrderBy(p => p.QuantiteStock)
                .ToListAsync();

            ViewBag.LotsPeremption = await _context.Lots
                .Include(l => l.Produit)
                .Where(l => l.Quantite > 0 && l.DatePeremption <= dateLimite)
                .OrderBy(l => l.DatePeremption)
                .ToListAsync();

            ViewBag.Mouvements = await _context.MouvementsStock
                .Include(m => m.Produit)
                .Include(m => m.Utilisateur)
                .OrderByDescending(m => m.DateMouvement)
                .Take(30)
                .ToListAsync();

            ViewBag.Produits = await _context.Produits.Where(p => !p.EstArchive).OrderBy(p => p.Nom).ToListAsync();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.GestionnaireStock}")]
        public async Task<IActionResult> Ajuster(int produitId, string typeMouvement, int quantite, string motif)
        {
            if (quantite <= 0)
            {
                TempData["Error"] = "La quantité doit être positive.";
                return RedirectToAction(nameof(Index));
            }

            var produit = await _context.Produits.FindAsync(produitId);
            if (produit == null) return NotFound();

            if (typeMouvement == "Sortie" && produit.QuantiteStock < quantite)
            {
                TempData["Error"] = "Stock insuffisant pour effectuer cette sortie.";
                return RedirectToAction(nameof(Index));
            }

            produit.QuantiteStock += (typeMouvement == "Entrée" ? quantite : -quantite);
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            _context.MouvementsStock.Add(new MouvementStock
            {
                ProduitId = produitId,
                TypeMouvement = typeMouvement,
                Quantite = quantite,
                Motif = string.IsNullOrWhiteSpace(motif) ? "Ajustement manuel" : motif,
                UtilisateurId = userId
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Mouvement de stock enregistré.";
            return RedirectToAction(nameof(Index));
        }
    }
}
