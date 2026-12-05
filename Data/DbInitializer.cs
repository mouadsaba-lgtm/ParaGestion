using ParaGestion.Models;
using ParaGestion.Services;

namespace ParaGestion.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context, IPasswordService passwordService)
        {
            if (context.Utilisateurs.Any()) return;

            var admin = new Utilisateur
            {
                Nom = "Alami",
                Prenom = "Karim",
                Email = "admin@paragestion.ma",
                MotDePasseHash = passwordService.HashPassword("Admin@123"),
                Role = RolesUtilisateur.Administrateur,
                EstActif = true
            };
            var vendeur = new Utilisateur
            {
                Nom = "Bennani",
                Prenom = "Salma",
                Email = "vendeur@paragestion.ma",
                MotDePasseHash = passwordService.HashPassword("Vendeur@123"),
                Role = RolesUtilisateur.Vendeur,
                EstActif = true
            };
            var stockiste = new Utilisateur
            {
                Nom = "Idrissi",
                Prenom = "Youssef",
                Email = "stock@paragestion.ma",
                MotDePasseHash = passwordService.HashPassword("Stock@123"),
                Role = RolesUtilisateur.GestionnaireStock,
                EstActif = true
            };
            context.Utilisateurs.AddRange(admin, vendeur, stockiste);
            context.SaveChanges();

            var categories = new[]
            {
                new Categorie { Nom = "Soins du visage", Description = "Crèmes hydratantes, sérums, nettoyants et anti-âge" },
                new Categorie { Nom = "Solaires", Description = "Protections solaires SPF 50+, après-soleil" },
                new Categorie { Nom = "Capillaires", Description = "Shampoings traitants, lotions anti-chute" },
                new Categorie { Nom = "Hygiène", Description = "Gels lavants, déodorants, soins bucco-dentaires" },
                new Categorie { Nom = "Bébé & Maman", Description = "Laits nettoyants, crèmes de change, soins pédiatriques" },
                new Categorie { Nom = "Compléments alimentaires", Description = "Vitamines, magnésium, immunité et bien-être" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            var produits = new[]
            {
                new Produit { Reference = "PARA-001", Nom = "Anthelios UVMune 400 Fluide SPF50+", Marque = "La Roche-Posay", CategorieId = categories[1].Id, PrixAchat = 135m, PrixVente = 195m, QuantiteStock = 28, SeuilMinimal = 10, CodeBarres = "3337875797597", Description = "Très haute protection solaire visage peau sensible" },
                new Produit { Reference = "PARA-002", Nom = "Sensibio H2O Eau Micellaire 500ml", Marque = "Bioderma", CategorieId = categories[0].Id, PrixAchat = 110m, PrixVente = 165m, QuantiteStock = 35, SeuilMinimal = 10, CodeBarres = "3401345935571", Description = "Eau micellaire démaquillante peaux sensibles" },
                new Produit { Reference = "PARA-003", Nom = "Cicalfate+ Crème Réparatrice 100ml", Marque = "Avène", CategorieId = categories[0].Id, PrixAchat = 85m, PrixVente = 130m, QuantiteStock = 4, SeuilMinimal = 8, CodeBarres = "3282770204667", Description = "Crème réparatrice protectrice apaisante" },
                new Produit { Reference = "PARA-004", Nom = "Dercos Shampoing Anti-Chute 400ml", Marque = "Vichy", CategorieId = categories[2].Id, PrixAchat = 120m, PrixVente = 179m, QuantiteStock = 18, SeuilMinimal = 6, CodeBarres = "3337871331283", Description = "Shampoing énergisant à l'Aminexil" },
                new Produit { Reference = "PARA-005", Nom = "Gel Lavant Doux Bébé 500ml", Marque = "Mustela", CategorieId = categories[4].Id, PrixAchat = 75m, PrixVente = 115m, QuantiteStock = 22, SeuilMinimal = 8, CodeBarres = "3504105028503", Description = "Gel lavant corps et cheveux dès la naissance" },
                new Produit { Reference = "PARA-006", Nom = "Magnésium Marin + Vitamine B6 (60 gél.)", Marque = "Arkopharma", CategorieId = categories[5].Id, PrixAchat = 65m, PrixVente = 110m, QuantiteStock = 3, SeuilMinimal = 10, CodeBarres = "3578835501124", Description = "Réduction de la fatigue et équilibre nerveux" },
                new Produit { Reference = "PARA-007", Nom = "Lipikar Syndet AP+ 400ml", Marque = "La Roche-Posay", CategorieId = categories[3].Id, PrixAchat = 125m, PrixVente = 185m, QuantiteStock = 15, SeuilMinimal = 5, CodeBarres = "3337875537315", Description = "Crème lavante relipidante anti-irritations" },
                new Produit { Reference = "PARA-008", Nom = "Vitamine C 1000mg Effervescente", Marque = "UPSA", CategorieId = categories[5].Id, PrixAchat = 40m, PrixVente = 68m, QuantiteStock = 0, SeuilMinimal = 10, CodeBarres = "3585551234567", Description = "Tonus et défenses immunitaires" }
            };
            context.Produits.AddRange(produits);
            context.SaveChanges();

            var lots = new[]
            {
                new Lot { ProduitId = produits[0].Id, NumeroLot = "LRP-2026-A1", Quantite = 28, DatePeremption = DateTime.Today.AddMonths(14) },
                new Lot { ProduitId = produits[1].Id, NumeroLot = "BIO-2026-B4", Quantite = 35, DatePeremption = DateTime.Today.AddMonths(18) },
                new Lot { ProduitId = produits[2].Id, NumeroLot = "AVE-2025-C2", Quantite = 4, DatePeremption = DateTime.Today.AddDays(18) }, // Alerte péremption RG08
                new Lot { ProduitId = produits[5].Id, NumeroLot = "ARK-2025-M9", Quantite = 3, DatePeremption = DateTime.Today.AddDays(12) }  // Alerte péremption RG08
            };
            context.Lots.AddRange(lots);

            var clients = new[]
            {
                new Client { Nom = "Tazi", Prenom = "Nadia", Telephone = "0661234567", Email = "nadia.tazi@email.com", PointsFidelite = 140 },
                new Client { Nom = "Chraibi", Prenom = "Omar", Telephone = "0662987654", Email = "omar.chraibi@email.com", PointsFidelite = 85 },
                new Client { Nom = "Fassi", Prenom = "Meryem", Telephone = "0670112233", Email = "meryem.fassi@email.com", PointsFidelite = 210 }
            };
            context.Clients.AddRange(clients);

            var fournisseurs = new[]
            {
                new Fournisseur { Entreprise = "DermoMaroc Distribution", Contact = "Hicham Mansouri", Telephone = "0522334455", Email = "commandes@dermomaroc.ma", Adresse = "Zone Industrielle Sidi Maarouf, Casablanca" },
                new Fournisseur { Entreprise = "ParaSanté Logistics", Contact = "Sanaa Berrada", Telephone = "0537667788", Email = "pro@parasante.ma", Adresse = "Quartier Agdal, Rabat" }
            };
            context.Fournisseurs.AddRange(fournisseurs);
            context.SaveChanges();

            // Ventes de démonstration sur les 3 derniers mois pour alimenter Chart.js
            var rnd = new Random(42);
            int numFacture = 1;
            for (int mois = 2; mois >= 0; mois--)
            {
                for (int k = 0; k < 4; k++)
                {
                    var dateV = DateTime.Today.AddMonths(-mois).AddDays(-rnd.Next(1, 20));
                    var p1 = produits[rnd.Next(0, 7)];
                    var p2 = produits[rnd.Next(0, 7)];
                    int q1 = rnd.Next(1, 4);
                    int q2 = rnd.Next(1, 3);
                    decimal brut = p1.PrixVente * q1 + (p1.Id != p2.Id ? p2.PrixVente * q2 : 0);
                    decimal remise = k % 2 == 0 ? 10m : 0m;
                    decimal total = brut - remise;

                    var vente = new Vente
                    {
                        DateVente = dateV,
                        ClientId = clients[rnd.Next(clients.Length)].Id,
                        UtilisateurId = vendeur.Id,
                        MontantBrut = brut,
                        Remise = remise,
                        MontantTotal = total,
                        Statut = StatutVente.Validee
                    };
                    vente.DetailsVente.Add(new DetailVente { ProduitId = p1.Id, Quantite = q1, PrixUnitaireVente = p1.PrixVente, PrixAchatUnitaire = p1.PrixAchat });
                    if (p1.Id != p2.Id)
                    {
                        vente.DetailsVente.Add(new DetailVente { ProduitId = p2.Id, Quantite = q2, PrixUnitaireVente = p2.PrixVente, PrixAchatUnitaire = p2.PrixAchat });
                    }
                    vente.Paiements.Add(new Paiement { ModePaiement = k % 2 == 0 ? "Carte bancaire" : "Espèces", Montant = total, DatePaiement = dateV });
                    vente.Facture = new Facture
                    {
                        NumeroFacture = $"FAC-{dateV.Year}-{numFacture:D5}",
                        DateEmission = dateV,
                        MontantTotal = total,
                        InfosMagasin = "ParaGestion - Parapharmacie | Avenue Mohammed V, Témara"
                    };
                    numFacture++;
                    context.Ventes.Add(vente);
                }
            }
            context.SaveChanges();
        }
    }
}
