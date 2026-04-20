using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Data
{
    public enum StatutCommande
    {
        Panier,
        EnAttente,
        Passee,
        Annulee
    }
    public class Commande
    {
        public int Id { get; set; }

        public required int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        public required StatutCommande Statut { get; set; }
        // panier, en_attente, passee, annulee

        public DateTime? DatePassage { get; set; }

        public required int? AdresseId { get; set; } // nullable pour panier

        public Adresse? Adresse { get; set; }

        public override string ToString()
        {
            return $"Commande #{Id} - {Statut}";
        }
    }
}
