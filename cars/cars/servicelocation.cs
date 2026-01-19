using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace cars
{
    public static class ServiceLocation
    {
     
        public static List<CategorieVoiture> Categories = new List<CategorieVoiture>
        {
            new CategorieVoiture("Economique", 200) { ListeVoitures = new List<Voiture>() },
            new CategorieVoiture("Classique", 400) { ListeVoitures = new List<Voiture>() },
            new CategorieVoiture("Premium", 800) { ListeVoitures = new List<Voiture>() }
        };

        static ServiceLocation()
        {
            foreach (var cat in Categories) foreach (var car in cat.ListeVoitures) car.Categorie = cat;
        }

        
        private static string AppFolder => AppDomain.CurrentDomain.BaseDirectory;
        private static string DossierData => Path.Combine(AppFolder, "Data");
        private static string FichierStock => Path.Combine(DossierData, "stock_models.txt");
        private static string FichierRentals => Path.Combine(DossierData, "rentals.txt");

 
        public static List<string> GetModelImages(string modelName)
        {
            var images = new List<string>();
            string assetsPath = Path.Combine(AppFolder, "assets");
            if (!Directory.Exists(assetsPath)) assetsPath = Path.Combine(AppFolder, "Assets");
            if (!Directory.Exists(assetsPath)) return images;

            string searchKey = modelName.Replace(" ", "").ToLower();

            try
            {
                string[] subDirectories = Directory.GetDirectories(assetsPath);
                foreach (string dir in subDirectories)
                {
                    string folderName = new DirectoryInfo(dir).Name.Replace(" ", "").ToLower();
                    if (folderName.Contains(searchKey) || searchKey.Contains(folderName))
                    {
                        var files = Directory.GetFiles(dir, "*.*")
                            .Where(s => s.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                        s.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                                        s.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                        s.EndsWith(".webp", StringComparison.OrdinalIgnoreCase));
                        images.AddRange(files);
                    }
                }
            }
            catch { }

            if (images.Count == 0)
            {
                var rootFiles = Directory.GetFiles(assetsPath, "*.*")
                    .Where(s => s.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                s.EndsWith(".png", StringComparison.OrdinalIgnoreCase));
                foreach (var file in rootFiles)
                {
                    string fName = Path.GetFileNameWithoutExtension(file).Replace(" ", "").ToLower();
                    if (fName.Contains(searchKey)) images.Add(file);
                }
            }
            if (images.Count == 0) images.Add("https://upload.wikimedia.org/wikipedia/commons/thumb/6/65/No-Image-Placeholder.svg/330px-No-Image-Placeholder.svg.png");
            return images;
        }

      
        public static void Charger()
        {
            foreach (var cat in Categories) cat.ListeVoitures.Clear();
            if (!Directory.Exists(DossierData)) Directory.CreateDirectory(DossierData);
            if (!File.Exists(FichierStock)) return;

            try
            {
                string[] lignes = File.ReadAllLines(FichierStock);
                foreach (string ligne in lignes)
                {
                    if (string.IsNullOrWhiteSpace(ligne)) continue;
                    string[] parts = ligne.Split(';');
                    if (parts.Length >= 4)
                    {
                        string make = parts[0].Trim().ToUpper();
                        string model = parts[1].Trim().ToUpper();
                        string catName = parts[2].Trim();
                        if (!int.TryParse(parts[3].Trim(), out int dispo)) dispo = 0;

                        var targetCategory = Categories.FirstOrDefault(c => c.Nom.Equals(catName, StringComparison.OrdinalIgnoreCase));
                        if (targetCategory != null)
                        {
                            var imgs = GetModelImages(model);
                            targetCategory.ListeVoitures.Add(new Voiture
                            {
                                Modele = $"{make} {model}",
                                Disponible = dispo,
                                Categorie = targetCategory,
                                ImageUrl = imgs.FirstOrDefault(),
                                FicheTechnique = "Description automatique."
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erreur chargement: " + ex.Message); }
        }

        public static bool AjouterVoiture(string marque, string modele, string categorie, int stock, string imageSourcePath = null)
        {
            try
            {
                marque = marque.ToUpper();
                modele = modele.ToUpper();

                if (!Directory.Exists(DossierData)) Directory.CreateDirectory(DossierData);
                string line = $"{marque};{modele};{categorie};{stock}";
                File.AppendAllText(FichierStock, line + Environment.NewLine);

                string folderName = modele.Replace(" ", "");
                string binAssetsPath = Path.Combine(AppFolder, "assets");
                string binNewCarPath = Path.Combine(binAssetsPath, folderName);
                string projectRoot = Path.GetFullPath(Path.Combine(AppFolder, @"..\..\.."));
                string srcAssetsPath = Path.Combine(projectRoot, "assets");
                string srcNewCarPath = Path.Combine(srcAssetsPath, folderName);
                bool isDevEnvironment = Directory.Exists(srcAssetsPath);

                Directory.CreateDirectory(binNewCarPath);
                if (isDevEnvironment) Directory.CreateDirectory(srcNewCarPath);

                if (!string.IsNullOrEmpty(imageSourcePath) && File.Exists(imageSourcePath))
                {
                    string extension = Path.GetExtension(imageSourcePath);
                    string fileName = $"{folderName}{extension}";
                    string destBin = Path.Combine(binNewCarPath, fileName);
                    File.Copy(imageSourcePath, destBin, true);
                    if (isDevEnvironment)
                    {
                        string destSrc = Path.Combine(srcNewCarPath, fileName);
                        File.Copy(imageSourcePath, destSrc, true);
                    }
                }

                var targetCategory = Categories.FirstOrDefault(c => c.Nom.Equals(categorie, StringComparison.OrdinalIgnoreCase));
                if (targetCategory != null)
                {
                    var imgs = GetModelImages(modele);
                    targetCategory.ListeVoitures.Add(new Voiture
                    {
                        Modele = $"{marque} {modele}",
                        Disponible = stock,
                        Categorie = targetCategory,
                        ImageUrl = imgs.FirstOrDefault(),
                        FicheTechnique = "Nouvelle voiture ajoutée."
                    });
                }
                return true;
            }
            catch (Exception) { return false; }
        }

        public static bool Louer(Utilisateur client, Voiture voiture, int jours, Utilisateur agent)
        {
            if (voiture.Disponible > 0)
            {
                voiture.Disponible--;
                SauvegarderStock();
                string line = $"{client.Nom}|{voiture.Modele}|{jours}|{DateTime.Now}|false|{client.Telephone}|{client.Cin}|{agent.Nom}";
                File.AppendAllText(FichierRentals, line + Environment.NewLine);
                return true;
            }
            return false;
        }

        public static decimal Retourner(Location loc)
        {
            if (loc.EstRetournee) return 0;
            loc.Voiture.Disponible++;
            SauvegarderStock();
            UpdateRentalFile(loc);
            loc.EstRetournee = true;
            return loc.DureeJours * loc.Voiture.Categorie.PrixParJour;
        }

        private static void UpdateRentalFile(Location locToReturn)
        {
            if (!File.Exists(FichierRentals)) return;
            var lines = File.ReadAllLines(FichierRentals).ToList();
            for (int i = 0; i < lines.Count; i++)
            {
                var parts = lines[i].Split('|');
                if (parts.Length >= 5 && parts[0] == locToReturn.User.Nom && parts[1] == locToReturn.Voiture.Modele && parts[4].ToLower() == "false")
                {
                    string newLine = $"{parts[0]}|{parts[1]}|{parts[2]}|{parts[3]}|true";
                    for (int j = 5; j < parts.Length; j++) newLine += "|" + parts[j]; 
                    lines[i] = newLine;
                    break;
                }
            }
            File.WriteAllLines(FichierRentals, lines);
        }

        public static void SauvegarderStock()
        {
            try
            {
                if (!Directory.Exists(DossierData)) Directory.CreateDirectory(DossierData);
                using (StreamWriter sw = new StreamWriter(FichierStock))
                {
                    foreach (var cat in Categories)
                    {
                        foreach (var v in cat.ListeVoitures)
                        {
                            string[] parts = v.Modele.Split(new[] { ' ' }, 2);
                            string name = parts[0];
                            string model = parts.Length > 1 ? parts[1] : v.Modele;
                            sw.WriteLine($"{name};{model};{cat.Nom};{v.Disponible}");
                        }
                    }
                }
            }
            catch { }
        }

        public static List<Location> GetAgentRentals(Utilisateur currentAgent)
        {
            var list = new List<Location>();
            if (!File.Exists(FichierRentals)) return list;
            var lines = File.ReadAllLines(FichierRentals);

            foreach (var line in lines)
            {
                var parts = line.Split('|');
           
                bool isMyShift = (parts.Length >= 8 && parts[7] == currentAgent.Nom);

                if (parts.Length >= 5 && parts[4].ToLower() == "false" && isMyShift)
                {
                    var cat = Categories.FirstOrDefault(c => c.ListeVoitures.Any(v => v.Modele.Equals(parts[1], StringComparison.OrdinalIgnoreCase)));
                    var car = cat?.ListeVoitures.FirstOrDefault(v => v.Modele.Equals(parts[1], StringComparison.OrdinalIgnoreCase));

                    if (car != null)
                    {
                        Utilisateur customer = new Utilisateur(parts.Length > 6 ? parts[6] : "N/A", parts[0]);
                        customer.Telephone = parts.Length > 5 ? parts[5] : "No Phone";

                        list.Add(new Location
                        {
                            User = customer,
                            Voiture = car,
                            DureeJours = int.Parse(parts[2]),
                            DateLocation = DateTime.Parse(parts[3]),
                            EstRetournee = false
                        });
                    }
                }
            }
            return list;
        }

   
        public static List<Location> GetAllActiveRentals()
        {
            var list = new List<Location>();
            if (!File.Exists(FichierRentals)) return list;
            var lines = File.ReadAllLines(FichierRentals);

            foreach (var line in lines)
            {
                var parts = line.Split('|');
           
                if (parts.Length >= 5 && parts[4].ToLower() == "false")
                {
                    var cat = Categories.FirstOrDefault(c => c.ListeVoitures.Any(v => v.Modele.Equals(parts[1], StringComparison.OrdinalIgnoreCase)));
                    var car = cat?.ListeVoitures.FirstOrDefault(v => v.Modele.Equals(parts[1], StringComparison.OrdinalIgnoreCase));

                    if (car != null)
                    {
                        Utilisateur customer = new Utilisateur(parts.Length > 6 ? parts[6] : "N/A", parts[0]);
                        customer.Telephone = parts.Length > 5 ? parts[5] : "No Phone";

                        list.Add(new Location
                        {
                            User = customer,
                            Voiture = car,
                            DureeJours = int.Parse(parts[2]),
                            DateLocation = DateTime.Parse(parts[3]),
                            EstRetournee = false
                        });
                    }
                }
            }
            return list;
        }

        public static List<Location> GetAllRentalsHistory()
        {
            var list = new List<Location>();
            if (!File.Exists(FichierRentals)) return list;
            var lines = File.ReadAllLines(FichierRentals);

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length >= 5)
                {
                    var cat = Categories.FirstOrDefault(c => c.ListeVoitures.Any(v => v.Modele.Equals(parts[1], StringComparison.OrdinalIgnoreCase)));
                    var car = cat?.ListeVoitures.FirstOrDefault(v => v.Modele.Equals(parts[1], StringComparison.OrdinalIgnoreCase));

                    if (car != null)
                    {
                        Utilisateur customer = new Utilisateur(parts.Length > 6 ? parts[6] : "N/A", parts[0]);
                        customer.Telephone = parts.Length > 5 ? parts[5] : "N/A";

                        bool isReturned = parts[4].ToLower() == "true";

                        list.Add(new Location
                        {
                            User = customer,
                            Voiture = car,
                            DureeJours = int.Parse(parts[2]),
                            DateLocation = DateTime.Parse(parts[3]),
                            EstRetournee = isReturned
                        });
                    }
                }
            }
            return list.OrderByDescending(x => x.DateLocation).ToList();
        }
    }
}