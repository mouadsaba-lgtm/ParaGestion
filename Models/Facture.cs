using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParaGestion.Models
{
    public class Facture
    {
        public int Id { get; set; }

        [Required, StringLength(40)]
        public string NumeroFacture { get; set; } = string.Empty;

        public int VenteId { get; set; }
        public Vente? Vente { get; set; }

        public DateTime DateEmission { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }

        [StringLength(300)]
        public string InfosMagasin { get; set; } = string.Empty;
    }
}
