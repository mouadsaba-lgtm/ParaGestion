using System.ComponentModel.DataAnnotations;

namespace ParaGestion.Models
{
    public static class RolesUtilisateur
    {
        public const string Administrateur = "Administrateur";
        public const string Vendeur = "Vendeur";
        public const string GestionnaireStock = "GestionnaireStock";
    }

    public class Utilisateur
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Nom { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Prenom { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string MotDePasseHash { get; set; } = string.Empty;

        [Required, StringLength(40)]
        public string Role { get; set; } = RolesUtilisateur.Vendeur;

        public bool EstActif { get; set; } = true;
        public DateTime DateCreation { get; set; } = DateTime.Now;

        public string NomComplet => $"{Prenom} {Nom}";
    }
}
