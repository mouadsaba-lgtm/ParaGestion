using System.ComponentModel.DataAnnotations;

namespace ParaGestion.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Nom { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Prenom { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Telephone { get; set; }

        [EmailAddress, StringLength(150)]
        public string? Email { get; set; }

        public DateTime DateInscription { get; set; } = DateTime.Now;
        public int PointsFidelite { get; set; } = 0;

        public string NomComplet => $"{Prenom} {Nom}";

        public ICollection<Vente> Ventes { get; set; } = new List<Vente>();
        public ICollection<Fidelite> HistoriqueFidelite { get; set; } = new List<Fidelite>();
    }
}
