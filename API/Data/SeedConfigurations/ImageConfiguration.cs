using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.SeedConfigurations
{
    public class ImageConfiguration : IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> builder)
        {
            builder.HasData(
                new Image { Id = 1, ProduitId = 1, Url = "/images/produits/smartphone-galaxy-1.jpg" },
                new Image { Id = 2, ProduitId = 1, Url = "/images/produits/smartphone-galaxy-2.jpg" },
                new Image { Id = 3, ProduitId = 2, Url = "/images/produits/laptop-probook-1.jpg" },
                new Image { Id = 4, ProduitId = 2, Url = "/images/produits/laptop-probook-2.jpg" },
                new Image { Id = 5, ProduitId = 3, Url = "/images/produits/casque-bluetooth-1.jpg" },
                new Image { Id = 6, ProduitId = 4, Url = "/images/produits/tshirt-premium-1.jpg" },
                new Image { Id = 7, ProduitId = 5, Url = "/images/produits/jean-classique-1.jpg" },
                new Image { Id = 8, ProduitId = 6, Url = "/images/produits/lampe-bureau-1.jpg" },
                new Image { Id = 9, ProduitId = 7, Url = "/images/produits/ensemble-jardinage-1.jpg" },
                new Image { Id = 10, ProduitId = 8, Url = "/images/produits/ballon-soccer-1.jpg" },
                new Image { Id = 11, ProduitId = 9, Url = "/images/produits/raquette-tennis-1.jpg" },
                new Image { Id = 12, ProduitId = 10, Url = "/images/produits/roman-bestseller-1.jpg" }
            );
        }
    }
}
