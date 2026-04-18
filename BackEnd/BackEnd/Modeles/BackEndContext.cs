using Microsoft.EntityFrameworkCore;

namespace BackEnd.Modeles
{
    public class BackEndContext: DbContext
    {
        public DbSet<Adresse> Adresses { get; set; }
        public DbSet<Avis> Aviss { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Produitcommande> Produitcommandes { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produitcommande>()
                .Property(x => x.PrixUnitaire)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Produit>()
                .Property(x => x.Prix)
                .HasPrecision(18, 2);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        =>
       options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=BackEnd;Trusted_Connection = True;");
    }
}

