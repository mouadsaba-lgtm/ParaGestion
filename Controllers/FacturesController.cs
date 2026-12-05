using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;

namespace ParaGestion.Controllers
{
    [Authorize]
    public class FacturesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FacturesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var factures = await _context.Factures
                .Include(f => f.Vente).ThenInclude(v => v!.Client)
                .OrderByDescending(f => f.DateEmission)
                .ToListAsync();
            return View(factures);
        }

        public async Task<IActionResult> Details(int id)
        {
            var facture = await _context.Factures
                .Include(f => f.Vente).ThenInclude(v => v!.Client)
                .Include(f => f.Vente).ThenInclude(v => v!.Utilisateur)
                .Include(f => f.Vente).ThenInclude(v => v!.Paiements)
                .Include(f => f.Vente).ThenInclude(v => v!.DetailsVente).ThenInclude(d => d.Produit)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (facture == null) return NotFound();
            return View(facture);
        }
    }
}
