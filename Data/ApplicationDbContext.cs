using Microsoft.EntityFrameworkCore;
using ParaGestion.Models;

namespace ParaGestion.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
        public DbSet<Categorie> Categories => Set<Categorie>();
        public DbSet<Produit> Produits => Set<Produit>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Fournisseur> Fournisseurs => Set<Fournisseur>();
        public DbSet<Vente> Ventes => Set<Vente>();
        public DbSet<DetailVente> DetailsVente => Set<DetailVente>();
        public DbSet<Facture> Factures => Set<Facture>();
        public DbSet<Commande> Commandes => Set<Commande>();
        public DbSet<DetailCommande> DetailsCommande => Set<DetailCommande>();
        public DbSet<Lot> Lots => Set<Lot>();
        public DbSet<MouvementStock> MouvementsStock => Set<MouvementStock>();
        public DbSet<Paiement> Paiements => Set<Paiement>();
        public DbSet<Fidelite> Fidelite => Set<Fidelite>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Utilisateur>().ToTable("Utilisateurs");
            modelBuilder.Entity<Utilisateur>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Categorie>().ToTable("Categories");
            modelBuilder.Entity<Categorie>().HasIndex(c => c.Nom).IsUnique();

            modelBuilder.Entity<Produit>().ToTable("Produits");
            modelBuilder.Entity<Produit>().HasIndex(p => p.Reference).IsUnique(); // RG01
            modelBuilder.Entity<Produit>()
                .HasOne(p => p.Categorie)
                .WithMany(c => c.Produits)
                .HasForeignKey(p => p.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Client>().ToTable("Clients");
            modelBuilder.Entity<Fournisseur>().ToTable("Fournisseurs");

            modelBuilder.Entity<Vente>().ToTable("Ventes");
            modelBuilder.Entity<Vente>()
                .HasOne(v => v.Client)
                .WithMany(c => c.Ventes)
                .HasForeignKey(v => v.ClientId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Vente>()
                .HasOne(v => v.Utilisateur)
                .WithMany()
                .HasForeignKey(v => v.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetailVente>().ToTable("DetailsVente");
            modelBuilder.Entity<DetailVente>()
                .HasOne(d => d.Vente)
                .WithMany(v => v.DetailsVente)
                .HasForeignKey(d => d.VenteId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<DetailVente>()
                .HasOne(d => d.Produit)
                .WithMany(p => p.DetailsVente)
                .HasForeignKey(d => d.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Facture>().ToTable("Factures");
            modelBuilder.Entity<Facture>().HasIndex(f => f.NumeroFacture).IsUnique(); // RG05
            modelBuilder.Entity<Facture>()
                .HasOne(f => f.Vente)
                .WithOne(v => v.Facture)
                .HasForeignKey<Facture>(f => f.VenteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Commande>().ToTable("Commandes");
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Fournisseur)
                .WithMany(f => f.Commandes)
                .HasForeignKey(c => c.FournisseurId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Utilisateur)
                .WithMany()
                .HasForeignKey(c => c.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetailCommande>().ToTable("DetailsCommande");
            modelBuilder.Entity<DetailCommande>()
                .HasOne(d => d.Commande)
                .WithMany(c => c.DetailsCommande)
                .HasForeignKey(d => d.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<DetailCommande>()
                .HasOne(d => d.Produit)
                .WithMany()
                .HasForeignKey(d => d.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lot>().ToTable("Lots");
            modelBuilder.Entity<MouvementStock>().ToTable("MouvementsStock");
            modelBuilder.Entity<Paiement>().ToTable("Paiements");
            modelBuilder.Entity<Fidelite>().ToTable("Fidelite");
        }
    }
}
