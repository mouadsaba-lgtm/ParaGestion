using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParaGestion.Models
{
    public class Lot
    {
        public int Id { get; set; }
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        [Required, StringLength(60)]
        public string NumeroLot { get; set; } = string.Empty;

        public int Quantite { get; set; }
        public DateTime DatePeremption { get; set; }
        public DateTime DateReception { get; set; } = DateTime.Now;
    }

    public class MouvementStock
    {
        public int Id { get; set; }
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        [Required, StringLength(30)]
        public string TypeMouvement { get; set; } = "Entrée"; // Entrée, Sortie, Retour, Ajustement

        public int Quantite { get; set; }
        public DateTime DateMouvement { get; set; } = DateTime.Now;

        [StringLength(250)]
        public string? Motif { get; set; }

        public int? UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }
    }

    public class Paiement
    {
        public int Id { get; set; }
        public int VenteId { get; set; }
        public Vente? Vente { get; set; }

        [Required, StringLength(40)]
        public string ModePaiement { get; set; } = "Espèces"; // Espèces, Carte bancaire, Chèque, Virement

        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? Reference { get; set; }
    }

    public class Fidelite
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public Client? Client { get; set; }

        public int? VenteId { get; set; }
        public Vente? Vente { get; set; }

        public int Points { get; set; }

        [Required, StringLength(30)]
        public string TypeOperation { get; set; } = "Gain"; // Gain, Utilisation

        public DateTime DateOperation { get; set; } = DateTime.Now;

        [StringLength(200)]
        public string? Description { get; set; }
    }
}
