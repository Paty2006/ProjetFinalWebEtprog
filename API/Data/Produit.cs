using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Data
{
    public class Produit
    {
        public int Id { get; set; }
        public required string Nom { get; set; }
        public required string Description { get; set; }
        public required decimal Prix { get; set; }
        public required int Stock { get; set; }

        public required int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        public override string ToString()
        {
            return $"{Nom} - {Prix:C} (Stock: {Stock})";
        }
    }
}
