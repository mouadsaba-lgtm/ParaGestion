using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;
using ParaGestion.Services;

namespace ParaGestion.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly ApplicationDbContext _context;

        public DashboardController(IDashboardService dashboardService, ApplicationDbContext context)
        {
            _dashboardService = dashboardService;
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? dateDebut, DateTime? dateFin, int? categorieId)
        {
            var debut = dateDebut ?? DateTime.Today.AddMonths(-3);
            var fin = dateFin ?? DateTime.Today;
            var vm = await _dashboardService.GetKpisAsync(debut, fin, categorieId);
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> ChartsData(DateTime? dateDebut, DateTime? dateFin, int? categorieId)
        {
            var debut = dateDebut ?? DateTime.Today.AddMonths(-3);
            var fin = dateFin ?? DateTime.Today;
            var data = await _dashboardService.GetChartsDataAsync(debut, fin, categorieId);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> ExportCsv(DateTime? dateDebut, DateTime? dateFin, int? categorieId)
        {
            var debut = (dateDebut ?? DateTime.Today.AddMonths(-3)).Date;
            var fin = (dateFin ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);

            var ventes = await _context.Ventes
                .Include(v => v.Client)
                .Include(v => v.Facture)
                .Include(v => v.DetailsVente).ThenInclude(d => d.Produit)
                .Where(v => v.Statut == StatutVente.Validee && v.DateVente >= debut && v.DateVente <= fin)
                .OrderByDescending(v => v.DateVente)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Facture;Date;Client;MontantBrut;Remise;MontantTotal;BeneficeEstime");
            foreach (var v in ventes)
            {
                decimal cout = v.DetailsVente.Sum(d => d.PrixAchatUnitaire * d.Quantite);
                decimal benef = v.MontantTotal - cout;
                sb.AppendLine($"{v.Facture?.NumeroFacture};{v.DateVente:yyyy-MM-dd HH:mm};{v.Client?.NomComplet ?? "Client de passage"};{v.MontantBrut:F2};{v.Remise:F2};{v.MontantTotal:F2};{benef:F2}");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"Rapport_Ventes_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}
