using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;
using ParaGestion.ViewModels;

namespace ParaGestion.Services
{
    public interface ICommandeService
    {
        Task<(bool Success, string Message)> EnregistrerReceptionAsync(int commandeId, List<ReceptionLigneDto> receptions, int utilisateurId);
    }

    public class CommandeService : ICommandeService
    {
        private readonly ApplicationDbContext _context;

        public CommandeService(ApplicationDbContext context)
        {
            _context = context;
        }

        // RG04: Le stock augmente uniquement après la réception effective d'une commande fournisseur
        public async Task<(bool Success, string Message)> EnregistrerReceptionAsync(
            int commandeId, List<ReceptionLigneDto> receptions, int utilisateurId)
        {
            var commande = await _context.Commandes
                .Include(c => c.DetailsCommande)
                .FirstOrDefaultAsync(c => c.Id == commandeId);

            if (commande == null) return (false, "Commande introuvable.");
            if (commande.Statut == StatutCommande.Annulee || commande.Statut == StatutCommande.Recue)
                return (false, "Cette commande ne peut plus être réceptionnée.");

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var rec in receptions.Where(r => r.QuantiteRecueMaintenant > 0))
                {
                    var detail = commande.DetailsCommande.FirstOrDefault(d => d.Id == rec.DetailCommandeId);
                    if (detail == null) continue;

                    detail.QuantiteRecue += rec.QuantiteRecueMaintenant;

                    var produit = await _context.Produits.FindAsync(detail.ProduitId);
                    if (produit != null)
                    {
                        produit.QuantiteStock += rec.QuantiteRecueMaintenant;

                        _context.Lots.Add(new Lot
                        {
                            ProduitId = produit.Id,
                            NumeroLot = string.IsNullOrWhiteSpace(rec.NumeroLot) ? $"LOT-{DateTime.Now:yyyyMMdd}-{detail.Id}" : rec.NumeroLot,
                            Quantite = rec.QuantiteRecueMaintenant,
                            DatePeremption = rec.DatePeremption == default ? DateTime.Today.AddYears(1) : rec.DatePeremption,
                            DateReception = DateTime.Now
                        });

                        _context.MouvementsStock.Add(new MouvementStock
                        {
                            ProduitId = produit.Id,
                            TypeMouvement = "Entrée",
                            Quantite = rec.QuantiteRecueMaintenant,
                            Motif = $"Réception commande fournisseur #{commande.Id}",
                            UtilisateurId = utilisateurId
                        });
                    }
                }

                bool toutRecu = commande.DetailsCommande.All(d => d.QuantiteRecue >= d.QuantiteCommandee);
                bool auMoinsUnRecu = commande.DetailsCommande.Any(d => d.QuantiteRecue > 0);

                commande.Statut = toutRecu
                    ? StatutCommande.Recue
                    : (auMoinsUnRecu ? StatutCommande.PartiellementRecue : commande.Statut);

                if (toutRecu) commande.DateReception = DateTime.Now;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, $"Réception enregistrée. Statut de la commande : {commande.Statut}.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Erreur : {ex.Message}");
            }
        }
    }
}
