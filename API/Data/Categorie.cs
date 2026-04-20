using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Data
{
    public class Categorie
    {
        public int Id { get; set; }
        public required string Nom { get; set; }

        public override string ToString()
        {
            return Nom;
        }
    }
}
