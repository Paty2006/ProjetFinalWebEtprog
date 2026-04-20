using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Data
{
    public class Avis
    {
        public int Id { get; set; }

        public required int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        public required int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        public int Note { get; set; } // ex: 1 à 5
        public string Commentaire { get; set; }

        public  DateTime DateCreation { get; set; }

        public override string ToString()
        {
            return $"⭐ {Note}/5 - {Commentaire}";
        }
    }
}
