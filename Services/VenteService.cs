using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;
using ParaGestion.ViewModels;

namespace ParaGestion.Services
{
    public interface IVenteService
    {
        Task<(bool Success, string Message, Vente? Vente)> ValiderVenteAsync(CreerVenteRequest request, int utilisateurId, string roleUtilisateur);
        Task<(bool Success, string Message)> AnnulerOuRetournerVenteAsync(int venteId, string nouveauStatut, int utilisateurId);
    }

    public class VenteService : IVenteService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public VenteService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<(bool Success, string Message, Vente? Vente)> ValiderVenteAsync(
            CreerVenteRequest request, int utilisateurId, string roleUtilisateur)
        {
            if (request.Lignes == null || !request.Lignes.Any())
                return (false, "Le panier est vide.", null);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                decimal montantBrut = 0m;
                var details = new List<DetailVente>();

                foreach (var ligne in request.Lignes)
                {
                    if (ligne.Quantite <= 0)
                        return (false, "Les quantités doivent être strictement positives.", null);

                    var produit = await _context.Produits.FirstOrDefaultAsync(p => p.Id == ligne.ProduitId && !p.EstArchive);
                    if (produit == null)
                        return (false, $"Produit introuvable (ID {ligne.ProduitId}).", null);

                    // RG02: Une vente ne peut pas être validée si la quantité demandée dépasse le stock disponible
                    if (produit.QuantiteStock < ligne.Quantite)
                        return (false, $"Stock insuffisant pour '{produit.Nom}' (Disponible : {produit.QuantiteStock}).", null);

                    montantBrut += (produit.PrixVente * ligne.Quantite) - ligne.RemiseLigne;

                    details.Add(new DetailVente
                    {
                        ProduitId = produit.Id,
                        Quantite = ligne.Quantite,
                        PrixUnitaireVente = produit.PrixVente,
                        PrixAchatUnitaire = produit.PrixAchat,
                        RemiseLigne = ligne.RemiseLigne
                    });

                    // RG03: Mise à jour automatique du stock
                    produit.QuantiteStock -= ligne.Quantite;

                    _context.MouvementsStock.Add(new MouvementStock
                    {
                        ProduitId = produit.Id,
                        TypeMouvement = "Sortie",
                        Quantite = ligne.Quantite,
                        Motif = "Vente validée",
                        UtilisateurId = utilisateurId
                    });
                }

                // RG06: Vérification des autorisations de remise selon le rôle
                decimal maxRemisePourcent = roleUtilisateur == RolesUtilisateur.Administrateur
                    ? 100m
                    : _config.GetValue<decimal>("ParaGestionSettings:RemiseMaxVendeurPourcent", 10m);

                decimal remisePoints = 0m;
                Client? client = null;
                if (request.ClientId.HasValue)
                {
                    client = await _context.Clients.FindAsync(request.ClientId.Value);
                    if (client != null && request.PointsUtilises > 0)
                    {
                        if (request.PointsUtilises > client.PointsFidelite)
                            return (false, "Points de fidélité insuffisants.", null);
                        remisePoints = request.PointsUtilises * 0.5m; // 1 point = 0.50 MAD
                    }
                }

                decimal pourcentRemise = montantBrut > 0 ? (request.Remise / montantBrut) * 100m : 0m;
                if (pourcentRemise > maxRemisePourcent)
                    return (false, $"Remise non autorisée ({pourcentRemise:F1}% > max {maxRemisePourcent}%).", null);

                decimal totalRemise = request.Remise + remisePoints;
                decimal montantTotal = Math.Max(0m, montantBrut - totalRemise);

                var vente = new Vente
                {
                    DateVente = DateTime.Now,
                    ClientId = request.ClientId,
                    UtilisateurId = utilisateurId,
                    MontantBrut = montantBrut,
                    Remise = totalRemise,
                    MontantTotal = montantTotal,
                    Statut = StatutVente.Validee,
                    DetailsVente = details
                };

                _context.Ventes.Add(vente);
                await _context.SaveChangesAsync();

                // Paiement
                _context.Paiements.Add(new Paiement
                {
                    VenteId = vente.Id,
                    ModePaiement = request.ModePaiement,
                    Montant = montantTotal,
                    Reference = request.ReferencePaiement
                });

                // RG05: Génération d'une facture avec numéro unique
                int annee = DateTime.Now.Year;
                int countFactures = await _context.Factures.CountAsync() + 1;
                string numeroFacture = $"FAC-{annee}-{countFactures:D5}";
                string infosMagasin = $"{_config["ParaGestionSettings:NomMagasin"]} | {_config["ParaGestionSettings:AdresseMagasin"]} | {_config["ParaGestionSettings:TelephoneMagasin"]}";

                _context.Factures.Add(new Facture
                {
                    NumeroFacture = numeroFacture,
                    VenteId = vente.Id,
                    DateEmission = DateTime.Now,
                    MontantTotal = montantTotal,
                    InfosMagasin = infosMagasin
                });

                // Fidélité client
                if (client != null)
                {
                    if (request.PointsUtilises > 0)
                    {
                        client.PointsFidelite -= request.PointsUtilises;
                        _context.Fidelite.Add(new Fidelite
                        {
                            ClientId = client.Id,
                            VenteId = vente.Id,
                            Points = -request.PointsUtilises,
                            TypeOperation = "Utilisation",
                            Description = $"Utilisation sur facture {numeroFacture}"
                        });
                    }

                    int taux = _config.GetValue<int>("ParaGestionSettings:TauxPointsFidelite", 10);
                    int pointsGagnes = (int)(montantTotal / Math.Max(1, taux));
                    if (pointsGagnes > 0)
                    {
                        client.PointsFidelite += pointsGagnes;
                        _context.Fidelite.Add(new Fidelite
                        {
                            ClientId = client.Id,
                            VenteId = vente.Id,
                            Points = pointsGagnes,
                            TypeOperation = "Gain",
                            Description = $"Achat facture {numeroFacture}"
                        });
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, $"Vente validée avec succès (Facture {numeroFacture}).", vente);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Erreur lors de la validation : {ex.Message}", null);
            }
        }

        // RG09: Les ventes annulées ou retournées sont tracées et leur impact sur le stock est enregistré
        public async Task<(bool Success, string Message)> AnnulerOuRetournerVenteAsync(int venteId, string nouveauStatut, int utilisateurId)
        {
            var vente = await _context.Ventes
                .Include(v => v.DetailsVente)
                .FirstOrDefaultAsync(v => v.Id == venteId);

            if (vente == null) return (false, "Vente introuvable.");
            if (vente.Statut != StatutVente.Validee) return (false, "Cette vente a déjà été annulée ou retournée.");

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                vente.Statut = nouveauStatut;
                foreach (var detail in vente.DetailsVente)
                {
                    var produit = await _context.Produits.FindAsync(detail.ProduitId);
                    if (produit != null)
                    {
                        produit.QuantiteStock += detail.Quantite;
                        _context.MouvementsStock.Add(new MouvementStock
                        {
                            ProduitId = produit.Id,
                            TypeMouvement = "Retour",
                            Quantite = detail.Quantite,
                            Motif = $"Vente #{vente.Id} ({nouveauStatut})",
                            UtilisateurId = utilisateurId
                        });
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, $"Vente #{vente.Id} marquée comme '{nouveauStatut}' et stock rétabli.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Erreur : {ex.Message}");
            }
        }
    }
}
