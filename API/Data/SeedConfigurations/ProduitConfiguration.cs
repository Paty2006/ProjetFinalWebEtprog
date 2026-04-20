using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.SeedConfigurations
{
    public class ProduitConfiguration : IEntityTypeConfiguration<Produit>
    {
        public void Configure(EntityTypeBuilder<Produit> builder)
        {
            builder.HasData(
                new Produit { Id = 1, Nom = "Smartphone Galaxy", Description = "Téléphone intelligent avec écran AMOLED 6.5 pouces", Prix = 899.99m, Stock = 50, CategorieId = 1 },
                new Produit { Id = 2, Nom = "Laptop ProBook", Description = "Ordinateur portable 15 pouces, 16Go RAM, SSD 512Go", Prix = 1299.99m, Stock = 25, CategorieId = 1 },
                new Produit { Id = 3, Nom = "Casque Bluetooth", Description = "Casque sans fil avec réduction de bruit active", Prix = 199.99m, Stock = 100, CategorieId = 1 },
                new Produit { Id = 4, Nom = "T-shirt Premium", Description = "T-shirt en coton biologique, coupe moderne", Prix = 29.99m, Stock = 200, CategorieId = 2 },
                new Produit { Id = 5, Nom = "Jean Classique", Description = "Jean coupe droite, denim de qualité", Prix = 79.99m, Stock = 150, CategorieId = 2 },
                new Produit { Id = 6, Nom = "Lampe de bureau LED", Description = "Lampe ajustable avec 3 niveaux de luminosité", Prix = 49.99m, Stock = 75, CategorieId = 3 },
                new Produit { Id = 7, Nom = "Ensemble jardinage", Description = "Kit complet avec pelle, râteau et gants", Prix = 34.99m, Stock = 60, CategorieId = 3 },
                new Produit { Id = 8, Nom = "Ballon de soccer", Description = "Ballon officiel taille 5", Prix = 24.99m, Stock = 120, CategorieId = 4 },
                new Produit { Id = 9, Nom = "Raquette de tennis", Description = "Raquette légère pour joueurs intermédiaires", Prix = 129.99m, Stock = 40, CategorieId = 4 },
                new Produit { Id = 10, Nom = "Roman bestseller", Description = "Le dernier roman de fiction populaire", Prix = 24.99m, Stock = 300, CategorieId = 5 }
            );
        }
    }
}
