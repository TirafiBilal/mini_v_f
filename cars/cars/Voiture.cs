namespace cars
{
    public class Voiture
    {
        public string Modele { get; set; }
        public int Disponible { get; set; }

        public string ImageUrl { get; set; }

        public string FicheTechnique { get; set; }
        public CategorieVoiture Categorie { get; set; }

        public string DisplayStock => $"{Disponible} Dispo";
    }
}