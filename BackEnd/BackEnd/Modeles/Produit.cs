using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Modeles
{
    public class Produit
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public decimal Prix { get; set; }
        public int Stock { get; set; }

        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        public override string ToString()
        {
            return $"{Nom} - {Prix:C} (Stock: {Stock})";
        }
    }
}
