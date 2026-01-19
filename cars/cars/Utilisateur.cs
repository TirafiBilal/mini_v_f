using System;

namespace cars
{
    public class Utilisateur
    {
        public string Cin { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }

     
        public string Password { get; set; }

        public string Telephone { get; set; }

       
        public Utilisateur(string cin, string nom)
        {
            this.Cin = cin;
            this.Nom = nom;
            this.Prenom = "";
            this.Password = "";
        }

 
        public Utilisateur()
        {
        }

        
        public override string ToString()
        {
            return $"{Prenom} {Nom}";
        }
    }
}