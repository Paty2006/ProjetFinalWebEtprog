
namespace BackEnd.Modeles
{
    public class Utilisateur
    {
        public int Id { get; set; }

        public required string Nom { get; set; }

        public required string Prenom { get; set; }

        public required string Email { get; set; }

        public required string MotDePasseHash { get; set; }

        public required string Role { get; set; } // "admin" ou "client"

        public override string ToString()
        {
            return $"{Prenom} {Nom} ({Email}) - {Role}";
        }
    }
}
