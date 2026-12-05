using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;
using ParaGestion.ViewModels;

namespace ParaGestion.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetKpisAsync(DateTime dateDebut, DateTime dateFin, int? categorieId);
        Task<object> GetChartsDataAsync(DateTime dateDebut, DateTime dateFin, int? categorieId);
    }

    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public DashboardService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<DashboardViewModel> GetKpisAsync(DateTime dateDebut, DateTime dateFin, int? categorieId)
        {
            var finInclusive = dateFin.Date.AddDays(1).AddTicks(-1);

            // RG10: Statistiques calculées uniquement à partir des ventes validées
            var ventesQuery = _context.Ventes
                .Include(v => v.DetailsVente)
                .ThenInclude(d => d.Produit)
                .Where(v => v.Statut == StatutVente.Validee && v.DateVente >= dateDebut.Date && v.DateVente <= finInclusive);

            var ventes = await ventesQuery.ToListAsync();

            decimal caTotal = 0m;
            decimal benefice = 0m;
            int qteTotale = 0;
            int nbVentes = 0;

            foreach (var v in ventes)
            {
                var details = categorieId.HasValue
                    ? v.DetailsVente.Where(d => d.Produit != null && d.Produit.CategorieId == categorieId.Value).ToList()
                    : v.DetailsVente.ToList();

                if (!details.Any()) continue;

                nbVentes++;
                decimal venteCa = categorieId.HasValue
                    ? details.Sum(d => (d.PrixUnitaireVente * d.Quantite) - d.RemiseLigne)
                    : v.MontantTotal;

                // RG11: Bénéfice = prix de vente - coût d'achat réel - remises
                decimal coutAchat = details.Sum(d => d.PrixAchatUnitaire * d.Quantite);
                caTotal += venteCa;
                benefice += (venteCa - coutAchat);
                qteTotale += details.Sum(d => d.Quantite);
            }

            int joursAlerte = _config.GetValue<int>("ParaGestionSettings:JoursAlertePeremption", 30);
            var dateLimite = DateTime.Today.AddDays(joursAlerte);

            return new DashboardViewModel
            {
                DateDebut = dateDebut,
                DateFin = dateFin,
                CategorieId = categorieId,
                ChiffreAffairesTotal = caTotal,
                NombreVentes = nbVentes,
                QuantiteTotaleVendue = qteTotale,
                PanierMoyen = nbVentes > 0 ? caTotal / nbVentes : 0m,
                BeneficeEstime = benefice,
                ProduitsEnRupture = await _context.Produits.CountAsync(p => !p.EstArchive && p.QuantiteStock == 0),
                ProduitsSousSeuil = await _context.Produits.CountAsync(p => !p.EstArchive && p.QuantiteStock > 0 && p.QuantiteStock <= p.SeuilMinimal),
                LotsProchesPeremption = await _context.Lots.CountAsync(l => l.Quantite > 0 && l.DatePeremption <= dateLimite),
                Categories = await _context.Categories.OrderBy(c => c.Nom).ToListAsync()
            };
        }

        public async Task<object> GetChartsDataAsync(DateTime dateDebut, DateTime dateFin, int? categorieId)
        {
            var finInclusive = dateFin.Date.AddDays(1).AddTicks(-1);

            var ventes = await _context.Ventes
                .Include(v => v.DetailsVente)
                .ThenInclude(d => d.Produit)
                .ThenInclude(p => p!.Categorie)
                .Where(v => v.Statut == StatutVente.Validee && v.DateVente >= dateDebut.Date && v.DateVente <= finInclusive)
                .ToListAsync();

            var detailsFiltres = ventes
                .SelectMany(v => v.DetailsVente.Select(d => new { Vente = v, Detail = d }))
                .Where(x => !categorieId.HasValue || (x.Detail.Produit != null && x.Detail.Produit.CategorieId == categorieId.Value))
                .ToList();

            // 1. Evolution du CA & Bénéfice par mois
            var parMois = detailsFiltres
                .GroupBy(x => new { x.Vente.DateVente.Year, x.Vente.DateVente.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    Label = $"{g.Key.Month:D2}/{g.Key.Year}",
                    CA = g.Sum(x => (x.Detail.PrixUnitaireVente * x.Detail.Quantite) - x.Detail.RemiseLigne),
                    Benefice = g.Sum(x => ((x.Detail.PrixUnitaireVente - x.Detail.PrixAchatUnitaire) * x.Detail.Quantite) - x.Detail.RemiseLigne)
                })
                .ToList();

            // 2. Top produits vendus
            var topProduits = detailsFiltres
                .GroupBy(x => x.Detail.Produit?.Nom ?? "Inconnu")
                .Select(g => new
                {
                    Produit = g.Key,
                    Quantite = g.Sum(x => x.Detail.Quantite),
                    CA = g.Sum(x => (x.Detail.PrixUnitaireVente * x.Detail.Quantite) - x.Detail.RemiseLigne)
                })
                .OrderByDescending(x => x.CA)
                .Take(7)
                .ToList();

            // 3. Répartition des ventes par catégorie
            var parCategorie = detailsFiltres
                .GroupBy(x => x.Detail.Produit?.Categorie?.Nom ?? "Autre")
                .Select(g => new
                {
                    Categorie = g.Key,
                    CA = g.Sum(x => (x.Detail.PrixUnitaireVente * x.Detail.Quantite) - x.Detail.RemiseLigne)
                })
                .OrderByDescending(x => x.CA)
                .ToList();

            return new
            {
                evolutionMensuelle = parMois,
                topProduits,
                parCategorie
            };
        }
    }
}
