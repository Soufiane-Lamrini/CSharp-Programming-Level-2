using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SecureVault
{
    public static class clsCrypto
    {

        public static string GenerateSalt()
        {
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                byte[] bytes = new byte[16];
                rng.GetBytes(bytes);  
                return Convert.ToBase64String(bytes);
            }
        }
        public static string ComputeHash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public static string HashPassword(string password, string salt)
        {
            return ComputeHash(salt + password);
        }

        public static string Encrypt(string plainText, string key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                // Set the key and IV for AES encryption
                aesAlg.Key = GetKeyBytes(key);
                aesAlg.GenerateIV();

                // Create an encryptor
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);


                // Encrypt the data
                using (var msEncrypt = new System.IO.MemoryStream())
                {
                    msEncrypt.Write(aesAlg.IV, 0, aesAlg.IV.Length);
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new System.IO.StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }


                    // Return the encrypted data as a Base64-encoded string
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }


        public static string Decrypt(string cipherText, string key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                // Set the key and IV for AES decryption
                aesAlg.Key = GetKeyBytes(key);

                byte[] fullCipher = Convert.FromBase64String(cipherText);
                if (fullCipher.Length < 32)
                    throw new CryptographicException("Données invalides");

                byte[] iv = new byte[16];

                Array.Copy(fullCipher, 0, iv, 0, 16);

                aesAlg.IV = iv;

                // Create a decryptor
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);


                // Decrypt the data
                using (var msDecrypt = new MemoryStream(fullCipher, 16, fullCipher.Length - 16))
                using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (var srDecrypt = new System.IO.StreamReader(csDecrypt))
                {
                    // Read the decrypted data from the StreamReader
                    return srDecrypt.ReadToEnd();
                }
            }
        }

        private static byte[] GetKeyBytes(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("La clé est vide.");

            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            if (keyBytes.Length != 16)
                throw new ArgumentException("La clé doit faire exactement 16 octets (16 caractères ASCII).");

            return keyBytes;
        }
    }
}
