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
    [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.GestionnaireStock}")]
    public class CommandesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICommandeService _commandeService;

        public CommandesController(ApplicationDbContext context, ICommandeService commandeService)
        {
            _context = context;
            _commandeService = commandeService;
        }

        public async Task<IActionResult> Index()
        {
            var commandes = await _context.Commandes
                .Include(c => c.Fournisseur)
                .Include(c => c.Utilisateur)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();
            return View(commandes);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Fournisseurs = await _context.Fournisseurs.OrderBy(f => f.Entreprise).ToListAsync();
            ViewBag.Produits = await _context.Produits.Where(p => !p.EstArchive).OrderBy(p => p.Nom).ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreerCommandeRequest request)
        {
            if (request.Lignes == null || !request.Lignes.Any())
                return BadRequest(new { success = false, message = "Ajoutez au moins un produit à la commande." });

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var commande = new Commande
            {
                FournisseurId = request.FournisseurId,
                UtilisateurId = userId,
                DateCommande = DateTime.Now,
                Statut = StatutCommande.Commandee,
                MontantTotal = request.Lignes.Sum(l => l.QuantiteCommandee * l.PrixAchatUnitaire),
                DetailsCommande = request.Lignes.Select(l => new DetailCommande
                {
                    ProduitId = l.ProduitId,
                    QuantiteCommandee = l.QuantiteCommandee,
                    PrixAchatUnitaire = l.PrixAchatUnitaire
                }).ToList()
            };

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, commandeId = commande.Id });
        }

        public async Task<IActionResult> Details(int id)
        {
            var commande = await _context.Commandes
                .Include(c => c.Fournisseur)
                .Include(c => c.DetailsCommande).ThenInclude(d => d.Produit)
                .FirstOrDefaultAsync(c => c.Id == id);
            return commande == null ? NotFound() : View(commande);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Receptionner(int id, List<ReceptionLigneDto> receptions)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var (success, message) = await _commandeService.EnregistrerReceptionAsync(id, receptions, userId);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
