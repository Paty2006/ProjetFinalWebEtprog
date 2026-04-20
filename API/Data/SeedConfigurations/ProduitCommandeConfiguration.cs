using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.SeedConfigurations
{
    public class ProduitCommandeConfiguration : IEntityTypeConfiguration<Produitcommande>
    {
        public void Configure(EntityTypeBuilder<Produitcommande> builder)
        {
            builder.HasData(
                new Produitcommande { Id = 1, CommandeId = 1, ProduitId = 1, Quantite = 1 },
                new Produitcommande { Id = 2, CommandeId = 1, ProduitId = 3, Quantite = 2 },
                new Produitcommande { Id = 3, CommandeId = 2, ProduitId = 4, Quantite = 3 },
                new Produitcommande { Id = 4, CommandeId = 2, ProduitId = 5, Quantite = 1 },
                new Produitcommande { Id = 5, CommandeId = 3, ProduitId = 2, Quantite = 1 },
                new Produitcommande { Id = 6, CommandeId = 4, ProduitId = 6, Quantite = 2 },
                new Produitcommande { Id = 7, CommandeId = 4, ProduitId = 7, Quantite = 1 },
                new Produitcommande { Id = 8, CommandeId = 5, ProduitId = 8, Quantite = 5 },
                new Produitcommande { Id = 9, CommandeId = 6, ProduitId = 9, Quantite = 1 },
                new Produitcommande { Id = 10, CommandeId = 6, ProduitId = 10, Quantite = 2 },
                new Produitcommande { Id = 11, CommandeId = 7, ProduitId = 1, Quantite = 1 },
                new Produitcommande { Id = 12, CommandeId = 8, ProduitId = 3, Quantite = 1 },
                new Produitcommande { Id = 13, CommandeId = 9, ProduitId = 4, Quantite = 4 },
                new Produitcommande { Id = 14, CommandeId = 10, ProduitId = 2, Quantite = 1 },
                new Produitcommande { Id = 15, CommandeId = 10, ProduitId = 6, Quantite = 1 }
            );
        }
    }
}
