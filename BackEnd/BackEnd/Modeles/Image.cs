using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Modeles
{
    public class Image
    {
        public int Id { get; set; }

        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        public string Url { get; set; }

        public override string ToString()
        {
            return Url;
        }
    }
}
