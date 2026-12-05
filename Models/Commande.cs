using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParaGestion.Models
{
    public static class StatutCommande
    {
        public const string EnPreparation = "En préparation";
        public const string EnAttente = "En attente";
        public const string Commandee = "Commandée";
        public const string PartiellementRecue = "Partiellement reçue";
        public const string Recue = "Reçue";
        public const string Annulee = "Annulée";
    }

    public class Commande
    {
        public int Id { get; set; }

        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }

        public int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        public DateTime DateCommande { get; set; } = DateTime.Now;
        public DateTime? DateReception { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }

        [Required, StringLength(40)]
        public string Statut { get; set; } = StatutCommande.EnPreparation;

        public ICollection<DetailCommande> DetailsCommande { get; set; } = new List<DetailCommande>();
    }

    public class DetailCommande
    {
        public int Id { get; set; }
        public int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        public int QuantiteCommandee { get; set; }
        public int QuantiteRecue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixAchatUnitaire { get; set; }
    }
}
