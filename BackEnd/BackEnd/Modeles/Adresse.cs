

namespace BackEnd.Modeles
{
    public class Adresse
    {
        public int Id { get; set; }

        public required string Rue { get; set; }

        public required int NumeroCivique { get; set; }

        public required string Ville { get; set; }

        public required string CodePostal { get; set; }

        public required string Pays { get; set; }

        public override string ToString()
        {
            return $"{Rue}, {Ville}, {CodePostal}, {Pays}";
        }
    }
}
