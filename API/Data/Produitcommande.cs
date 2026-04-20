using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Data
{
    public class Produitcommande
    {
        public int Id { get; set; }

        public required int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        public required int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        public required int Quantite { get; set; }

        public override string ToString()
        {
            return $"{Quantite} {ProduitId}";
        }
    }
}
