using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Data
{
    public class Image
    {
        public int Id { get; set; }

        public required int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        public required string Url { get; set; }

        public override string ToString()
        {
            return Url;
        }
    }
}
