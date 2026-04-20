using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.SeedConfigurations
{
    public class AdresseConfiguration : IEntityTypeConfiguration<Adresse>
    {
        public void Configure(EntityTypeBuilder<Adresse> builder)
        {
            builder.HasData(
                new Adresse { Id = 1, Rue = "La Fabrique", NumeroCivique = 1867, Ville = "Saguenay", CodePostal = "G7X 5W6", Pays = "Canada" },
                new Adresse { Id = 2, Rue = "Rue Sainte-Catherine", NumeroCivique = 1200, Ville = "Montréal", CodePostal = "H3B 1K9", Pays = "Canada" },
                new Adresse { Id = 3, Rue = "Boulevard Talbot", NumeroCivique = 555, Ville = "Saguenay", CodePostal = "G7H 4B1", Pays = "Canada" },
                new Adresse { Id = 4, Rue = "Avenue du Parc", NumeroCivique = 890, Ville = "Montréal", CodePostal = "H2V 4H6", Pays = "Canada" },
                new Adresse { Id = 5, Rue = "Rue Racine", NumeroCivique = 230, Ville = "Saguenay", CodePostal = "G7H 1R5", Pays = "Canada" },
                new Adresse { Id = 6, Rue = "Boulevard Saint-Laurent", NumeroCivique = 1020, Ville = "Montréal", CodePostal = "H2Z 1J5", Pays = "Canada" },
                new Adresse { Id = 7, Rue = "Chemin de la Réserve", NumeroCivique = 75, Ville = "Québec", CodePostal = "G1K 8A5", Pays = "Canada" },
                new Adresse { Id = 8, Rue = "Rue Wellington", NumeroCivique = 640, Ville = "Sherbrooke", CodePostal = "J1H 5C7", Pays = "Canada" },
                new Adresse { Id = 9, Rue = "Avenue Cartier", NumeroCivique = 315, Ville = "Québec", CodePostal = "G1R 2S3", Pays = "Canada" },
                new Adresse { Id = 10, Rue = "Boulevard René-Lévesque", NumeroCivique = 2000, Ville = "Montréal", CodePostal = "H3H 2T8", Pays = "Canada" }
            );
        }
    }
    
}
