using System.ComponentModel.DataAnnotations;

namespace ParaGestion.Models
{
    public class Fournisseur
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Entreprise { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Contact { get; set; }

        [StringLength(30)]
        public string? Telephone { get; set; }

        [EmailAddress, StringLength(150)]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Adresse { get; set; }

        [StringLength(500)]
        public string? InformationsComplementaires { get; set; }

        public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    }
}
