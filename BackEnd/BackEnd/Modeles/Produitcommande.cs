using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Modeles
{
    public class Produitcommande
    {
        public int Id { get; set; }

        public int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }

        public override string ToString()
        {
            return $"{ProduitId} x{Quantite} @ {PrixUnitaire:C}";
        }
    }
}
