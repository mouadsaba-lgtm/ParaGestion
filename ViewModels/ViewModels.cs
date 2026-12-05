using System.ComponentModel.DataAnnotations;
using ParaGestion.Models;

namespace ParaGestion.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "L'email est requis."), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis."), DataType(DataType.Password)]
        public string MotDePasse { get; set; } = string.Empty;

        public bool SeSouvenirDeMoi { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required, DataType(DataType.Password), Display(Name = "Mot de passe actuel")]
        public string MotDePasseActuel { get; set; } = string.Empty;

        [Required, MinLength(6), DataType(DataType.Password), Display(Name = "Nouveau mot de passe")]
        public string NouveauMotDePasse { get; set; } = string.Empty;

        [Required, Compare(nameof(NouveauMotDePasse)), DataType(DataType.Password), Display(Name = "Confirmer le mot de passe")]
        public string ConfirmationMotDePasse { get; set; } = string.Empty;
    }

    public class CreerVenteRequest
    {
        public int? ClientId { get; set; }
        public decimal Remise { get; set; }
        public int PointsUtilises { get; set; }
        public string ModePaiement { get; set; } = "Espèces";
        public string? ReferencePaiement { get; set; }
        public List<LignePanierDto> Lignes { get; set; } = new();
    }

    public class LignePanierDto
    {
        public int ProduitId { get; set; }
        public int Quantite { get; set; }
        public decimal RemiseLigne { get; set; }
    }

    public class CreerCommandeRequest
    {
        public int FournisseurId { get; set; }
        public List<LigneCommandeDto> Lignes { get; set; } = new();
    }

    public class LigneCommandeDto
    {
        public int ProduitId { get; set; }
        public int QuantiteCommandee { get; set; }
        public decimal PrixAchatUnitaire { get; set; }
    }

    public class ReceptionLigneDto
    {
        public int DetailCommandeId { get; set; }
        public int QuantiteRecueMaintenant { get; set; }
        public string NumeroLot { get; set; } = string.Empty;
        public DateTime DatePeremption { get; set; }
    }

    public class DashboardViewModel
    {
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public int? CategorieId { get; set; }

        public decimal ChiffreAffairesTotal { get; set; }
        public int NombreVentes { get; set; }
        public int QuantiteTotaleVendue { get; set; }
        public decimal PanierMoyen { get; set; }
        public decimal BeneficeEstime { get; set; }

        public int ProduitsEnRupture { get; set; }
        public int ProduitsSousSeuil { get; set; }
        public int LotsProchesPeremption { get; set; }

        public List<Categorie> Categories { get; set; } = new();
    }
}
