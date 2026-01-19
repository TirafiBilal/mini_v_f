using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace cars
{
    public static class UserService
    {
       
        private static string AppFolder => AppDomain.CurrentDomain.BaseDirectory;
        private static string UsersFile => Path.Combine(AppFolder, "Data", "users.txt");
        private static string RequestsFile => Path.Combine(AppFolder, "Data", "requests.txt");

     
        public static bool AuthenticateUser(string cin, string pass, out Utilisateur user)
        {
            user = null;
            if (!File.Exists(UsersFile)) return false;

            foreach (var line in File.ReadAllLines(UsersFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(';');
          
                if (parts.Length >= 4 && parts[2].Trim().Equals(cin.Trim(), StringComparison.OrdinalIgnoreCase) && parts[3].Trim() == pass)
                {
                    user = new Utilisateur(parts[2], parts[1])
                    {
                        Prenom = parts[0],
                        Password = parts[3]
                    };
                    return true;
                }
            }
            return false;
        }

     
        public static void RequestAccount(string prenom, string nom, string cin, string pass)
        {
       
            if (!Directory.Exists(Path.GetDirectoryName(RequestsFile)))
                Directory.CreateDirectory(Path.GetDirectoryName(RequestsFile));

           
            string line = $"{prenom};{nom};{cin};{pass}";
            File.AppendAllText(RequestsFile, line + Environment.NewLine);
        }

      
        public static List<Utilisateur> GetPendingRequests()
        {
            var list = new List<Utilisateur>();
            if (!File.Exists(RequestsFile)) return list;

            foreach (var line in File.ReadAllLines(RequestsFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(';');
                if (parts.Length >= 4)
                {
                    list.Add(new Utilisateur(parts[2], parts[1])
                    {
                        Prenom = parts[0],
                        Password = parts[3]
                    });
                }
            }
            return list;
        }

       
        public static void ApproveUser(Utilisateur user)
        {
           
            if (!Directory.Exists(Path.GetDirectoryName(UsersFile)))
                Directory.CreateDirectory(Path.GetDirectoryName(UsersFile));

            string line = $"{user.Prenom};{user.Nom};{user.Cin};{user.Password}";
            File.AppendAllText(UsersFile, line + Environment.NewLine);

         
            RejectUser(user);
        }

        // --- 5. REJECT/DELETE REQUEST (Admin Action) ---
        public static void RejectUser(Utilisateur user)
        {
            if (!File.Exists(RequestsFile)) return;

            var lines = File.ReadAllLines(RequestsFile).ToList();
           
            lines.RemoveAll(l => l.Contains(user.Cin));

            File.WriteAllLines(RequestsFile, lines);
        }

     
        public static List<Utilisateur> GetAllEmployees()
        {
            var list = new List<Utilisateur>();
            if (!File.Exists(UsersFile)) return list;

            foreach (var line in File.ReadAllLines(UsersFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(';');
                if (parts.Length >= 4)
                {
                    list.Add(new Utilisateur(parts[2], parts[1])
                    {
                        Prenom = parts[0],
                        Password = parts[3]
                    });
                }
            }
            return list;
        }

        public static void DeleteEmployee(Utilisateur user)
        {
            if (!File.Exists(UsersFile)) return;
            var lines = File.ReadAllLines(UsersFile).ToList();
            lines.RemoveAll(l => l.Contains(user.Cin));
            File.WriteAllLines(UsersFile, lines);
        }
    }
}