using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;

namespace ParaGestion.Controllers
{
    [Authorize(Roles = $"{RolesUtilisateur.Administrateur},{RolesUtilisateur.Vendeur}")]
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Clients.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(c => c.Nom.Contains(search) || c.Prenom.Contains(search) || (c.Telephone != null && c.Telephone.Contains(search)));
            }
            ViewBag.Search = search;
            return View(await query.OrderBy(c => c.Nom).ToListAsync());
        }

        public IActionResult Create() => View(new Client());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (!ModelState.IsValid) return View(client);
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Client ajouté.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            return client == null ? NotFound() : View(client);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.Id) return NotFound();
            if (!ModelState.IsValid) return View(client);
            _context.Update(client);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Fiche client mise à jour.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = await _context.Clients
                .Include(c => c.Ventes).ThenInclude(v => v.Facture)
                .Include(c => c.HistoriqueFidelite)
                .FirstOrDefaultAsync(c => c.Id == id);
            return client == null ? NotFound() : View(client);
        }
    }
}
