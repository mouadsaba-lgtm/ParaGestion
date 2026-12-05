using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParaGestion.Models
{
    public static class StatutVente
    {
        public const string Validee = "Validée";
        public const string Annulee = "Annulée";
        public const string Retournee = "Retournée";
    }

    public class Vente
    {
        public int Id { get; set; }
        public DateTime DateVente { get; set; } = DateTime.Now;

        public int? ClientId { get; set; }
        public Client? Client { get; set; }

        public int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantBrut { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Remise { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }

        [Required, StringLength(30)]
        public string Statut { get; set; } = StatutVente.Validee;

        public ICollection<DetailVente> DetailsVente { get; set; } = new List<DetailVente>();
        public Facture? Facture { get; set; }
        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
    }

    public class DetailVente
    {
        public int Id { get; set; }
        public int VenteId { get; set; }
        public Vente? Vente { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        public int Quantite { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaireVente { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixAchatUnitaire { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RemiseLigne { get; set; }

        [NotMapped]
        public decimal SousTotal => (PrixUnitaireVente * Quantite) - RemiseLigne;
    }
}
