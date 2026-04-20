using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Data.SeedConfigurations
{
    public class UtilisateurConfiguration : IEntityTypeConfiguration<Utilisateur>
    {
        public void Configure(EntityTypeBuilder<Utilisateur> builder)
        {
            builder.HasData(
                new Utilisateur { Id = 1, Nom = "Tremblay", Prenom = "Jean", Email = "jean.tremblay@email.com", MotDePasseHash = "hash_password_1", Role = "admin" },
                new Utilisateur { Id = 2, Nom = "Gagnon", Prenom = "Marie", Email = "marie.gagnon@email.com", MotDePasseHash = "hash_password_2", Role = "client" },
                new Utilisateur { Id = 3, Nom = "Roy", Prenom = "Pierre", Email = "pierre.roy@email.com", MotDePasseHash = "hash_password_3", Role = "client" },
                new Utilisateur { Id = 4, Nom = "Côté", Prenom = "Sophie", Email = "sophie.cote@email.com", MotDePasseHash = "hash_password_4", Role = "client" },
                new Utilisateur { Id = 5, Nom = "Bouchard", Prenom = "Luc", Email = "luc.bouchard@email.com", MotDePasseHash = "hash_password_5", Role = "client" },
                new Utilisateur { Id = 6, Nom = "Lavoie", Prenom = "Isabelle", Email = "isabelle.lavoie@email.com", MotDePasseHash = "hash_password_6", Role = "admin" },
                new Utilisateur { Id = 7, Nom = "Fortin", Prenom = "Marc", Email = "marc.fortin@email.com", MotDePasseHash = "hash_password_7", Role = "client" },
                new Utilisateur { Id = 8, Nom = "Gagné", Prenom = "Julie", Email = "julie.gagne@email.com", MotDePasseHash = "hash_password_8", Role = "client" },
                new Utilisateur { Id = 9, Nom = "Ouellet", Prenom = "François", Email = "francois.ouellet@email.com", MotDePasseHash = "hash_password_9", Role = "client" },
                new Utilisateur { Id = 10, Nom = "Pelletier", Prenom = "Anne", Email = "anne.pelletier@email.com", MotDePasseHash = "hash_password_10", Role = "client" }
            );
        }
    }
}
