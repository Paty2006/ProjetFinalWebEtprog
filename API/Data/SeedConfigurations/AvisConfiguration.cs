using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.SeedConfigurations
{
    public class AvisConfiguration : IEntityTypeConfiguration<Avis>
    {
        public void Configure(EntityTypeBuilder<Avis> builder)
        {
            builder.HasData(
                new Avis { Id = 1, ProduitId = 1, UtilisateurId = 2, Note = 5, Commentaire = "Excellent téléphone, très rapide!", DateCreation = new DateTime(2024, 1, 16, 10, 0, 0) },
                new Avis { Id = 2, ProduitId = 1, UtilisateurId = 3, Note = 4, Commentaire = "Bon produit mais batterie moyenne", DateCreation = new DateTime(2024, 1, 19, 14, 30, 0) },
                new Avis { Id = 3, ProduitId = 2, UtilisateurId = 4, Note = 5, Commentaire = "Parfait pour le travail et les jeux", DateCreation = new DateTime(2024, 1, 21, 9, 15, 0) },
                new Avis { Id = 4, ProduitId = 3, UtilisateurId = 5, Note = 4, Commentaire = "Très bon son, confortable à porter", DateCreation = new DateTime(2024, 1, 22, 16, 45, 0) },
                new Avis { Id = 5, ProduitId = 4, UtilisateurId = 7, Note = 5, Commentaire = "Qualité exceptionnelle du tissu", DateCreation = new DateTime(2024, 1, 23, 11, 0, 0) },
                new Avis { Id = 6, ProduitId = 5, UtilisateurId = 8, Note = 3, Commentaire = "Correct mais taille un peu grand", DateCreation = new DateTime(2024, 1, 24, 8, 30, 0) },
                new Avis { Id = 7, ProduitId = 6, UtilisateurId = 9, Note = 5, Commentaire = "Éclairage parfait pour mon bureau", DateCreation = new DateTime(2024, 1, 25, 13, 0, 0) },
                new Avis { Id = 8, ProduitId = 8, UtilisateurId = 10, Note = 4, Commentaire = "Bon ballon, bonne qualité", DateCreation = new DateTime(2024, 1, 26, 17, 15, 0) },
                new Avis { Id = 9, ProduitId = 9, UtilisateurId = 2, Note = 5, Commentaire = "Légère et maniable, je recommande!", DateCreation = new DateTime(2024, 1, 27, 10, 30, 0) },
                new Avis { Id = 10, ProduitId = 10, UtilisateurId = 3, Note = 4, Commentaire = "Histoire captivante, lu en 2 jours", DateCreation = new DateTime(2024, 1, 28, 14, 0, 0) }
            );
        }
    }
}
