using System;

namespace cars
{
    public class Location
    {
        public Utilisateur User { get; set; }
        public Voiture Voiture { get; set; }

        public int DureeJours { get; set; }
        public DateTime DateLocation { get; set; }
        public bool EstRetournee { get; set; }



        public string ClientName => User?.Nom?.ToUpper() ?? "CLIENT INCONNU";
        public string ClientCin => User?.Cin ?? "N/A";
        public string ClientPhone => User?.Telephone ?? "N/A";

        public string CarModel => Voiture?.Modele?.ToUpper() ?? "MODÈLE INCONNU";

        public decimal PrixTotal
        {
            get
            {
                if (Voiture != null && Voiture.Categorie != null)
                    return DureeJours * Voiture.Categorie.PrixParJour;
                return 0;
            }
        }

        public string DisplayPrice => $"{PrixTotal:N2} MAD";
        public string DisplayDate => $"Du {DateLocation.ToShortDateString()} • {DureeJours} jours";
    }
}