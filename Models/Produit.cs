using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParaGestion.Models
{
    public class Produit
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Référence")]
        public string Reference { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Catégorie")]
        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        [StringLength(100)]
        public string? Marque { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Prix d'achat")]
        [Range(0, 1000000)]
        public decimal PrixAchat { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Prix de vente")]
        [Range(0, 1000000)]
        public decimal PrixVente { get; set; }

        [Display(Name = "Quantité en stock")]
        public int QuantiteStock { get; set; }

        [Display(Name = "Seuil minimal")]
        public int SeuilMinimal { get; set; } = 5;

        [StringLength(64)]
        [Display(Name = "Code-barres")]
        public string? CodeBarres { get; set; }

        public bool EstArchive { get; set; } = false;

        public ICollection<Lot> Lots { get; set; } = new List<Lot>();
        public ICollection<MouvementStock> MouvementsStock { get; set; } = new List<MouvementStock>();
        public ICollection<DetailVente> DetailsVente { get; set; } = new List<DetailVente>();
    }
}
