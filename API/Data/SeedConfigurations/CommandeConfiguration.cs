using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.SeedConfigurations
{
    public class CommandeConfiguration : IEntityTypeConfiguration<Commande>
    {
        public void Configure(EntityTypeBuilder<Commande> builder)
        {
            builder.HasData(
                new Commande { Id = 1, UtilisateurId = 2, Statut = StatutCommande.Passee, DatePassage = new DateTime(2025, 1, 15, 10, 30, 0), AdresseId = 2 },
                new Commande { Id = 2, UtilisateurId = 3, Statut = StatutCommande.Passee, DatePassage = new DateTime(2025, 1, 18, 14, 45, 0), AdresseId = 3 },
                new Commande { Id = 3, UtilisateurId = 4, Statut = StatutCommande.EnAttente, DatePassage = new DateTime(2025, 1, 20, 9, 0, 0), AdresseId = 4 },
                new Commande { Id = 4, UtilisateurId = 5, Statut = StatutCommande.Panier, DatePassage = null, AdresseId = null },
                new Commande { Id = 5, UtilisateurId = 2, Statut = StatutCommande.Annulee, DatePassage = new DateTime(2025, 1, 10, 16, 20, 0), AdresseId = 2 },
                new Commande { Id = 6, UtilisateurId = 7, Statut = StatutCommande.Passee, DatePassage = new DateTime(2025, 1, 22, 11, 15, 0), AdresseId = 7 },
                new Commande { Id = 7, UtilisateurId = 8, Statut = StatutCommande.EnAttente, DatePassage = new DateTime(2025, 1, 23, 8, 30, 0), AdresseId = 8 },
                new Commande { Id = 8, UtilisateurId = 9, Statut = StatutCommande.Panier, DatePassage = null, AdresseId = null },
                new Commande { Id = 9, UtilisateurId = 10, Statut = StatutCommande.Passee, DatePassage = new DateTime(2025, 1, 25, 13, 0, 0), AdresseId = 9 },
                new Commande { Id = 10, UtilisateurId = 3, Statut = StatutCommande.Passee, DatePassage = new DateTime(2025, 1, 26, 17, 45, 0), AdresseId = 3 }
            );
        }
    }
}
