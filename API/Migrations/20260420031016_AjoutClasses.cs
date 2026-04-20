using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class AjoutClasses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Adresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumeroCivique = table.Column<int>(type: "int", nullable: false),
                    Ville = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodePostal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pays = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adresses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MotDePasseHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Produits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prix = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    CategorieId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produits_Categories_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Commandes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    DatePassage = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdresseId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commandes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Commandes_Adresses_AdresseId",
                        column: x => x.AdresseId,
                        principalTable: "Adresses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Commandes_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Aviss",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProduitId = table.Column<int>(type: "int", nullable: false),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<int>(type: "int", nullable: false),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aviss", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Aviss_Produits_ProduitId",
                        column: x => x.ProduitId,
                        principalTable: "Produits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Aviss_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProduitId = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Images_Produits_ProduitId",
                        column: x => x.ProduitId,
                        principalTable: "Produits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Produitcommandes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommandeId = table.Column<int>(type: "int", nullable: false),
                    ProduitId = table.Column<int>(type: "int", nullable: false),
                    Quantite = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produitcommandes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produitcommandes_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Produitcommandes_Produits_ProduitId",
                        column: x => x.ProduitId,
                        principalTable: "Produits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Adresses",
                columns: new[] { "Id", "CodePostal", "NumeroCivique", "Pays", "Rue", "Ville" },
                values: new object[,]
                {
                    { 1, "G7X 5W6", 1867, "Canada", "La Fabrique", "Saguenay" },
                    { 2, "H3B 1K9", 1200, "Canada", "Rue Sainte-Catherine", "Montréal" },
                    { 3, "G7H 4B1", 555, "Canada", "Boulevard Talbot", "Saguenay" },
                    { 4, "H2V 4H6", 890, "Canada", "Avenue du Parc", "Montréal" },
                    { 5, "G7H 1R5", 230, "Canada", "Rue Racine", "Saguenay" },
                    { 6, "H2Z 1J5", 1020, "Canada", "Boulevard Saint-Laurent", "Montréal" },
                    { 7, "G1K 8A5", 75, "Canada", "Chemin de la Réserve", "Québec" },
                    { 8, "J1H 5C7", 640, "Canada", "Rue Wellington", "Sherbrooke" },
                    { 9, "G1R 2S3", 315, "Canada", "Avenue Cartier", "Québec" },
                    { 10, "H3H 2T8", 2000, "Canada", "Boulevard René-Lévesque", "Montréal" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Nom" },
                values: new object[,]
                {
                    { 1, "Électronique" },
                    { 2, "Vêtements" },
                    { 3, "Maison et Jardin" },
                    { 4, "Sports et Loisirs" },
                    { 5, "Livres" },
                    { 6, "Alimentation" },
                    { 7, "Beauté et Santé" },
                    { 8, "Jouets" },
                    { 9, "Automobile" },
                    { 10, "Musique" }
                });

            migrationBuilder.InsertData(
                table: "Utilisateurs",
                columns: new[] { "Id", "Email", "MotDePasseHash", "Nom", "Prenom", "Role" },
                values: new object[,]
                {
                    { 1, "jean.tremblay@email.com", "hash_password_1", "Tremblay", "Jean", "admin" },
                    { 2, "marie.gagnon@email.com", "hash_password_2", "Gagnon", "Marie", "client" },
                    { 3, "pierre.roy@email.com", "hash_password_3", "Roy", "Pierre", "client" },
                    { 4, "sophie.cote@email.com", "hash_password_4", "Côté", "Sophie", "client" },
                    { 5, "luc.bouchard@email.com", "hash_password_5", "Bouchard", "Luc", "client" },
                    { 6, "isabelle.lavoie@email.com", "hash_password_6", "Lavoie", "Isabelle", "admin" },
                    { 7, "marc.fortin@email.com", "hash_password_7", "Fortin", "Marc", "client" },
                    { 8, "julie.gagne@email.com", "hash_password_8", "Gagné", "Julie", "client" },
                    { 9, "francois.ouellet@email.com", "hash_password_9", "Ouellet", "François", "client" },
                    { 10, "anne.pelletier@email.com", "hash_password_10", "Pelletier", "Anne", "client" }
                });

            migrationBuilder.InsertData(
                table: "Commandes",
                columns: new[] { "Id", "AdresseId", "DatePassage", "Statut", "UtilisateurId" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2025, 1, 15, 10, 30, 0, 0, DateTimeKind.Unspecified), 2, 2 },
                    { 2, 3, new DateTime(2025, 1, 18, 14, 45, 0, 0, DateTimeKind.Unspecified), 2, 3 },
                    { 3, 4, new DateTime(2025, 1, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, 4 },
                    { 4, null, null, 0, 5 },
                    { 5, 2, new DateTime(2025, 1, 10, 16, 20, 0, 0, DateTimeKind.Unspecified), 3, 2 },
                    { 6, 7, new DateTime(2025, 1, 22, 11, 15, 0, 0, DateTimeKind.Unspecified), 2, 7 },
                    { 7, 8, new DateTime(2025, 1, 23, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 8 },
                    { 8, null, null, 0, 9 },
                    { 9, 9, new DateTime(2025, 1, 25, 13, 0, 0, 0, DateTimeKind.Unspecified), 2, 10 },
                    { 10, 3, new DateTime(2025, 1, 26, 17, 45, 0, 0, DateTimeKind.Unspecified), 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "Produits",
                columns: new[] { "Id", "CategorieId", "Description", "Nom", "Prix", "Stock" },
                values: new object[,]
                {
                    { 1, 1, "Téléphone intelligent avec écran AMOLED 6.5 pouces", "Smartphone Galaxy", 899.99m, 50 },
                    { 2, 1, "Ordinateur portable 15 pouces, 16Go RAM, SSD 512Go", "Laptop ProBook", 1299.99m, 25 },
                    { 3, 1, "Casque sans fil avec réduction de bruit active", "Casque Bluetooth", 199.99m, 100 },
                    { 4, 2, "T-shirt en coton biologique, coupe moderne", "T-shirt Premium", 29.99m, 200 },
                    { 5, 2, "Jean coupe droite, denim de qualité", "Jean Classique", 79.99m, 150 },
                    { 6, 3, "Lampe ajustable avec 3 niveaux de luminosité", "Lampe de bureau LED", 49.99m, 75 },
                    { 7, 3, "Kit complet avec pelle, râteau et gants", "Ensemble jardinage", 34.99m, 60 },
                    { 8, 4, "Ballon officiel taille 5", "Ballon de soccer", 24.99m, 120 },
                    { 9, 4, "Raquette légère pour joueurs intermédiaires", "Raquette de tennis", 129.99m, 40 },
                    { 10, 5, "Le dernier roman de fiction populaire", "Roman bestseller", 24.99m, 300 }
                });

            migrationBuilder.InsertData(
                table: "Aviss",
                columns: new[] { "Id", "Commentaire", "DateCreation", "Note", "ProduitId", "UtilisateurId" },
                values: new object[,]
                {
                    { 1, "Excellent téléphone, très rapide!", new DateTime(2024, 1, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, 2 },
                    { 2, "Bon produit mais batterie moyenne", new DateTime(2024, 1, 19, 14, 30, 0, 0, DateTimeKind.Unspecified), 4, 1, 3 },
                    { 3, "Parfait pour le travail et les jeux", new DateTime(2024, 1, 21, 9, 15, 0, 0, DateTimeKind.Unspecified), 5, 2, 4 },
                    { 4, "Très bon son, confortable à porter", new DateTime(2024, 1, 22, 16, 45, 0, 0, DateTimeKind.Unspecified), 4, 3, 5 },
                    { 5, "Qualité exceptionnelle du tissu", new DateTime(2024, 1, 23, 11, 0, 0, 0, DateTimeKind.Unspecified), 5, 4, 7 },
                    { 6, "Correct mais taille un peu grand", new DateTime(2024, 1, 24, 8, 30, 0, 0, DateTimeKind.Unspecified), 3, 5, 8 },
                    { 7, "Éclairage parfait pour mon bureau", new DateTime(2024, 1, 25, 13, 0, 0, 0, DateTimeKind.Unspecified), 5, 6, 9 },
                    { 8, "Bon ballon, bonne qualité", new DateTime(2024, 1, 26, 17, 15, 0, 0, DateTimeKind.Unspecified), 4, 8, 10 },
                    { 9, "Légère et maniable, je recommande!", new DateTime(2024, 1, 27, 10, 30, 0, 0, DateTimeKind.Unspecified), 5, 9, 2 },
                    { 10, "Histoire captivante, lu en 2 jours", new DateTime(2024, 1, 28, 14, 0, 0, 0, DateTimeKind.Unspecified), 4, 10, 3 }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "ProduitId", "Url" },
                values: new object[,]
                {
                    { 1, 1, "/images/produits/smartphone-galaxy-1.jpg" },
                    { 2, 1, "/images/produits/smartphone-galaxy-2.jpg" },
                    { 3, 2, "/images/produits/laptop-probook-1.jpg" },
                    { 4, 2, "/images/produits/laptop-probook-2.jpg" },
                    { 5, 3, "/images/produits/casque-bluetooth-1.jpg" },
                    { 6, 4, "/images/produits/tshirt-premium-1.jpg" },
                    { 7, 5, "/images/produits/jean-classique-1.jpg" },
                    { 8, 6, "/images/produits/lampe-bureau-1.jpg" },
                    { 9, 7, "/images/produits/ensemble-jardinage-1.jpg" },
                    { 10, 8, "/images/produits/ballon-soccer-1.jpg" },
                    { 11, 9, "/images/produits/raquette-tennis-1.jpg" },
                    { 12, 10, "/images/produits/roman-bestseller-1.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Produitcommandes",
                columns: new[] { "Id", "CommandeId", "ProduitId", "Quantite" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 1, 3, 2 },
                    { 3, 2, 4, 3 },
                    { 4, 2, 5, 1 },
                    { 5, 3, 2, 1 },
                    { 6, 4, 6, 2 },
                    { 7, 4, 7, 1 },
                    { 8, 5, 8, 5 },
                    { 9, 6, 9, 1 },
                    { 10, 6, 10, 2 },
                    { 11, 7, 1, 1 },
                    { 12, 8, 3, 1 },
                    { 13, 9, 4, 4 },
                    { 14, 10, 2, 1 },
                    { 15, 10, 6, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Aviss_ProduitId",
                table: "Aviss",
                column: "ProduitId");

            migrationBuilder.CreateIndex(
                name: "IX_Aviss_UtilisateurId",
                table: "Aviss",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_AdresseId",
                table: "Commandes",
                column: "AdresseId");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_UtilisateurId",
                table: "Commandes",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Images_ProduitId",
                table: "Images",
                column: "ProduitId");

            migrationBuilder.CreateIndex(
                name: "IX_Produitcommandes_CommandeId",
                table: "Produitcommandes",
                column: "CommandeId");

            migrationBuilder.CreateIndex(
                name: "IX_Produitcommandes_ProduitId",
                table: "Produitcommandes",
                column: "ProduitId");

            migrationBuilder.CreateIndex(
                name: "IX_Produits_CategorieId",
                table: "Produits",
                column: "CategorieId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Aviss");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "Produitcommandes");

            migrationBuilder.DropTable(
                name: "Commandes");

            migrationBuilder.DropTable(
                name: "Produits");

            migrationBuilder.DropTable(
                name: "Adresses");

            migrationBuilder.DropTable(
                name: "Utilisateurs");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
