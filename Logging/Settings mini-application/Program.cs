using Microsoft.Win32;
using System;

namespace Settings_mini_application
{
    internal class Program
    {
        // Pour Registry.SetValue / GetValue : chemin COMPLET, avec la clé racine
        private const string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\MyMiniApp";

        // Pour OpenSubKey / DeleteSubKeyTree : chemin SANS la clé racine
        private const string SubKeyPath = @"SOFTWARE\MyMiniApp";

        // ============================================================
        // PARTIE 1 + 4 : ÉCRIRE (avec compteur de lancements)
        // ============================================================
        public static void SaveSettings()
        {
            try
            {
                // Lire le compteur actuel. GetValue retourne un object :
                // null si la valeur (ou la clé) n'existe pas encore.
                object saved = Registry.GetValue(KeyPath, "LaunchCount", null);

                // Premier lancement : on part de 0. Sinon : cast (int) de l'object.
                int count = (saved == null) ? 0 : (int)saved;
                count++;

                // SetValue crée la clé automatiquement si elle n'existe pas
                Registry.SetValue(KeyPath, "UserName", "Ali", RegistryValueKind.String);
                Registry.SetValue(KeyPath, "Theme", "Dark", RegistryValueKind.String);
                Registry.SetValue(KeyPath, "LaunchCount", count, RegistryValueKind.DWord);
                Registry.SetValue(KeyPath, "LastRun", DateTime.Now.ToString("yyyy-MM-dd HH:mm"), RegistryValueKind.String);

                Console.WriteLine("The values have been successfully recorded.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // ============================================================
        // PARTIE 2 : LIRE
        // ============================================================

        // Affiche "nom = valeur (Type)" ou "nom = not found" si la valeur est null
        private static void ShowValue(string name, object value)
        {
            if (value == null)
                Console.WriteLine($"{name} = not found");
            else
                Console.WriteLine($"{name} = {value} ({value.GetType().Name})");
        }

        public static void ReadSettings()
        {
            try
            {
                // On garde des object : pas de cast, donc pas de plantage si null
                ShowValue("UserName", Registry.GetValue(KeyPath, "UserName", null));
                ShowValue("Theme", Registry.GetValue(KeyPath, "Theme", null));
                ShowValue("LaunchCount", Registry.GetValue(KeyPath, "LaunchCount", null));   // type : Int32
                ShowValue("LastRun", Registry.GetValue(KeyPath, "LastRun", null));

                // La clé existe, la valeur "Language" non -> la valeur par défaut est retournée
                ShowValue("Language", Registry.GetValue(KeyPath, "Language", "English"));

                // La CLÉ n'existe pas -> GetValue retourne null, PAS la valeur par défaut
                object theme = Registry.GetValue(@"HKEY_CURRENT_USER\SOFTWARE\MyMiniAppXYZ", "Theme", "Light");
                Console.WriteLine($"Theme (fake key) = {theme ?? "(null)"}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // ============================================================
        // PARTIE 3 : SUPPRIMER UNE VALEUR
        // ============================================================
        public static void DeleteValue(string valueName)
        {
            try
            {
                // 1. Clé de base : la ruche (CurrentUser) + la vue (64 bits)
                // 2. Sous-clé ouverte en MODE ÉCRITURE (le true), indispensable pour supprimer
                // Les deux objets sont libérés automatiquement par using
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                using (RegistryKey key = baseKey.OpenSubKey(SubKeyPath, true))
                {
                    // La clé n'existe pas : OpenSubKey retourne null
                    if (key == null)
                    {
                        Console.WriteLine($"Registry key '{SubKeyPath}' not found.");
                        return;
                    }

                    // La valeur n'existe pas : DeleteValue lèverait une ArgumentException,
                    // donc on teste avant
                    if (key.GetValue(valueName) == null)
                    {
                        Console.WriteLine($"Value '{valueName}' not found.");
                        return;
                    }

                    key.DeleteValue(valueName);   // supprime SEULEMENT la valeur, la clé reste
                    Console.WriteLine($"Value '{valueName}' deleted.");
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Access denied: run the program as administrator.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // ============================================================
        // PARTIE 4 : SUPPRIMER LA CLÉ ENTIÈRE
        // ============================================================
        public static void DeleteKey()
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                {
                    // DeleteSubKeyTree supprime la clé, ses valeurs ET toutes ses sous-clés.
                    // Le false : pas d'exception si la clé n'existe pas.
                    baseKey.DeleteSubKeyTree(SubKeyPath, false);
                    Console.WriteLine("Key MyMiniApp deleted.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // ============================================================
        // PARTIE 4 : MENU QUI REGROUPE TOUT
        // ============================================================
        static void Main(string[] args)
        {
            string choice;

            do
            {
                Console.WriteLine();
                Console.WriteLine("1 - Save settings");
                Console.WriteLine("2 - Read settings");
                Console.WriteLine("3 - Delete a value");
                Console.WriteLine("4 - Delete the whole key");
                Console.WriteLine("0 - Exit");
                Console.Write("Your choice: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SaveSettings();
                        break;

                    case "2":
                        ReadSettings();
                        break;

                    case "3":
                        Console.Write("Value name to delete: ");
                        DeleteValue(Console.ReadLine());
                        break;

                    case "4":
                        // Confirmation : la suppression d'une clé est irréversible
                        Console.Write("Delete the whole key? (y/n): ");
                        if (Console.ReadLine().Trim().ToLower() == "y")
                            DeleteKey();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            while (choice != "0");
        }

        // ============================================================
        // PARTIE 5 : PIÈGES À RETENIR
        // ============================================================
        // 1. Registry.GetValue(...) as string sur un DWord retourne null (as ne plante pas).
        //    (string)valeur, lui, lèverait une InvalidCastException.
        // 2. GetValue retourne null si la CLÉ n'existe pas ; la valeur par défaut n'est
        //    retournée que si la clé existe et que la VALEUR est absente.
        // 3. (int)GetValue(...) plante sur null : toujours tester null avant le cast.
        // 4. Écrire dans HKEY_LOCAL_MACHINE demande les droits administrateur,
        //    sinon UnauthorizedAccessException (HKEY_CURRENT_USER n'en demande pas).
        // 5. DeleteValue sur une valeur absente lève une ArgumentException.
        // 6. DeleteSubKeyTree est irréversible : confirmer avant, tester sur ta propre clé.
    }
}