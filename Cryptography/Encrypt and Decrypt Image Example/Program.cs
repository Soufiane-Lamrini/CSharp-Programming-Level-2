using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AES_File_Encryption
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Chemins des fichiers
            string inputFile = "Original.txt";
            string encryptedFile = "Encrypted.txt";
            string decryptedFile = "Decrypted.txt";

            // Vérifier si le fichier original existe
            if (!File.Exists(inputFile))
            {
                File.WriteAllText(inputFile, "Bonjour ! Ceci est un message secret.");
            }

            // Créer un objet AES
            using (Aes aes = Aes.Create())
            {
                // Générer automatiquement une clé AES de 256 bits
                aes.KeySize = 256;
                aes.GenerateKey();

                // Générer un IV aléatoire de 128 bits (16 octets)
                aes.GenerateIV();

                // Récupérer la clé et l'IV
                byte[] key = aes.Key;
                byte[] iv = aes.IV;

                // Afficher les informations (uniquement pour l'apprentissage)
                Console.WriteLine("Cle AES : " + Convert.ToBase64String(key));
                Console.WriteLine("IV : " + Convert.ToBase64String(iv));

                // Chiffrer le fichier
                EncryptFile(inputFile, encryptedFile, key, iv);

                Console.WriteLine("\nFichier chiffre avec succes !");

                // Déchiffrer le fichier
                DecryptFile(encryptedFile, decryptedFile, key, iv);

                Console.WriteLine("Fichier dechiffre avec succes !");

                // Lire le contenu du fichier déchiffré
                string result = File.ReadAllText(decryptedFile);

                Console.WriteLine("\nContenu apres dechiffrement :");
                Console.WriteLine(result);
            }

            Console.ReadKey();
        }

        // Cette méthode chiffre un fichier avec AES
        static void EncryptFile(string inputFile, string outputFile, byte[] key, byte[] iv)
        {
            // Créer l'algorithme AES
            using (Aes aes = Aes.Create())
            {
                // Configurer AES avec la clé et l'IV
                aes.Key = key;
                aes.IV = iv;

                // Ouvrir le fichier original en lecture
                using (FileStream fsInput = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
                {
                    // Créer le fichier qui contiendra les données chiffrées
                    using (FileStream fsOutput = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                    {
                        // Créer l'objet qui réalise le chiffrement
                        using (ICryptoTransform encryptor = aes.CreateEncryptor())
                        {
                            // CryptoStream chiffre les données avant de les écrire
                            using (CryptoStream cryptoStream = new CryptoStream(
                                fsOutput, encryptor, CryptoStreamMode.Write))
                            {
                                // Enregistrer l'IV au début du fichier chiffré
                                fsOutput.Write(iv, 0, iv.Length);

                                // Lire les données originales et les envoyer au CryptoStream
                                // Elles seront automatiquement chiffrées avant leur écriture
                                fsInput.CopyTo(cryptoStream);
                            }
                        }
                    }
                }
            }
        }

        // Cette méthode déchiffre un fichier avec AES
        static void DecryptFile(string inputFile, string outputFile, byte[] key, byte[] iv)
        {
            // Créer l'algorithme AES
            using (Aes aes = Aes.Create())
            {
                // Utiliser la même clé et le même IV que lors du chiffrement
                aes.Key = key;
                aes.IV = iv;

                // Ouvrir le fichier chiffré en lecture
                using (FileStream fsInput = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
                {
                    // Créer le fichier qui recevra les données déchiffrées
                    using (FileStream fsOutput = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                    {
                        // Créer l'objet qui réalise le déchiffrement
                        using (ICryptoTransform decryptor = aes.CreateDecryptor())
                        {
                            // CryptoStream déchiffre les données avant de les écrire
                            using (CryptoStream cryptoStream = new CryptoStream(
                                fsOutput, decryptor, CryptoStreamMode.Write))
                            {
                                // Ignorer les 16 premiers octets qui contiennent l'IV
                                fsInput.Seek(iv.Length, SeekOrigin.Begin);

                                // Lire les données chiffrées et les envoyer au CryptoStream
                                // Elles seront automatiquement déchiffrées
                                fsInput.CopyTo(cryptoStream);
                            }
                        }
                    }
                }
            }
        }
    }
}