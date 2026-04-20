using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using API.Data;
using API.Data.SeedConfigurations;

namespace API.Data
{
    public class APIContext(DbContextOptions<APIContext> options) : DbContext(options)
    {

        public DbSet<API.Data.Adresse> Adresses { get; set; } = default!;
        public DbSet<API.Data.Avis> Aviss { get; set; } = default!;
        public DbSet<API.Data.Categorie> Categories { get; set; } = default!;
        public DbSet<API.Data.Commande> Commandes { get; set; } = default!;
        public DbSet<API.Data.Image> Images { get; set; } = default!;
        public DbSet<API.Data.Produit> Produits { get; set; } = default!;
        public DbSet<API.Data.Produitcommande> Produitcommandes { get; set; } = default!;
        public DbSet<API.Data.Utilisateur> Utilisateurs { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new AdresseConfiguration());
            modelBuilder.ApplyConfiguration(new AvisConfiguration());
            modelBuilder.ApplyConfiguration(new CategorieConfiguration());
            modelBuilder.ApplyConfiguration(new CommandeConfiguration());
            modelBuilder.ApplyConfiguration(new ImageConfiguration());
            modelBuilder.ApplyConfiguration(new ProduitCommandeConfiguration());
            modelBuilder.ApplyConfiguration(new ProduitConfiguration());
            modelBuilder.ApplyConfiguration(new UtilisateurConfiguration());
        }

    }
}
