using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.SeedConfigurations
{
    public class CategorieConfiguration : IEntityTypeConfiguration<Categorie>
    {
        public void Configure(EntityTypeBuilder<Categorie> builder)
        {
            builder.HasData(
                new Categorie { Id = 1, Nom = "Électronique" },
                new Categorie { Id = 2, Nom = "Vêtements" },
                new Categorie { Id = 3, Nom = "Maison et Jardin" },
                new Categorie { Id = 4, Nom = "Sports et Loisirs" },
                new Categorie { Id = 5, Nom = "Livres" },
                new Categorie { Id = 6, Nom = "Alimentation" },
                new Categorie { Id = 7, Nom = "Beauté et Santé" },
                new Categorie { Id = 8, Nom = "Jouets" },
                new Categorie { Id = 9, Nom = "Automobile" },
                new Categorie { Id = 10, Nom = "Musique" }
            );
        }
    }
}
