using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;
using ParaGestion.Services;
using ParaGestion.ViewModels;

namespace ParaGestion.Controllers
{
    [Authorize]
    public class VentesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IVenteService _venteService;

        public VentesController(ApplicationDbContext context, IVenteService venteService)
        {
            _context = context;
            _venteService = venteService;
        }

        public async Task<IActionResult> Index()
        {
            var ventes = await _context.Ventes
                .Include(v => v.Client)
                .Include(v => v.Utilisateur)
                .Include(v => v.Facture)
                .OrderByDescending(v => v.DateVente)
                .ToListAsync();
            return View(ventes);
        }

        [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.Vendeur}")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Produits = await _context.Produits
                .Include(p => p.Categorie)
                .Where(p => !p.EstArchive && p.QuantiteStock > 0)
                .OrderBy(p => p.Nom)
                .ToListAsync();

            ViewBag.Clients = await _context.Clients.OrderBy(c => c.Nom).ToListAsync();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.Vendeur}")]
        public async Task<IActionResult> Valider([FromBody] CreerVenteRequest request)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string role = User.FindFirstValue(ClaimTypes.Role) ?? RolesUtilisateur.Vendeur;

            var (success, message, vente) = await _venteService.ValiderVenteAsync(request, userId, role);
            if (!success) return BadRequest(new { success = false, message });

            var facture = await _context.Factures.FirstOrDefaultAsync(f => f.VenteId == vente!.Id);
            return Ok(new { success = true, message, venteId = vente!.Id, factureId = facture?.Id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.Vendeur}")]
        public async Task<IActionResult> Annuler(int id, string motif = "Annulée")
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string statut = motif == "Retournée" ? StatutVente.Retournee : StatutVente.Annulee;

            var (success, message) = await _venteService.AnnulerOuRetournerVenteAsync(id, statut, userId);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}
