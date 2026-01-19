using System.Collections.Generic;
using System.Linq; 

namespace cars
{
    public class CategorieVoiture
    {
        public string Nom { get; set; }
        public decimal PrixParJour { get; set; }

     
        public int Disponible => ListeVoitures.Sum(v => v.Disponible);

        public List<Voiture> ListeVoitures { get; set; } = new List<Voiture>();

        public CategorieVoiture(string nom, decimal prix)
        {
            Nom = nom;
            PrixParJour = prix;
        }
    }
}