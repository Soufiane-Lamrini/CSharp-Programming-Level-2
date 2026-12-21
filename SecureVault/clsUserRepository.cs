using System;
using System.IO;

namespace SecureVault
{
    public static class clsUserRepository
    {

        public enum enRegisterResult { Success, UserExists, InvalidUsername, WeakPassword }

        private const string FilePath = "users.txt";
        private const int MinPasswordLength = 8;

        public static bool IsUserExist(string username)
        {
            if (string.IsNullOrWhiteSpace(username) || !File.Exists(FilePath))
            {
                return false;
            }

            using (StreamReader sr = new StreamReader(FilePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split(';');
                    string storedUsername = parts[0].Trim();

                    if (storedUsername.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static enRegisterResult Register(string username, string password)
        {

            if (string.IsNullOrWhiteSpace(username) || username.IndexOf(';') >= 0)
            {
                return enRegisterResult.InvalidUsername;
            }

            if (password == null || password.Length < MinPasswordLength)
            {
                return enRegisterResult.WeakPassword;
            }

            if (IsUserExist(username))
            {
                return enRegisterResult.UserExists;
            }

            string salt = clsCrypto.GenerateSalt();
            string hash = clsCrypto.HashPassword(password, salt);

            using (StreamWriter sw = new StreamWriter(FilePath, true))
            {
                sw.WriteLine($"{username.Trim()};{salt};{hash}");
            }

            return enRegisterResult.Success;
        }

        public static bool Login(string username, string password)
        {

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password) || !File.Exists(FilePath))
            {
                return false;
            }


            using (StreamReader sr = new StreamReader(FilePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split(';');
                    if (parts.Length < 3)
                    {
                        continue;
                    }

                    string storedUsername = parts[0].Trim();
                    string salt = parts[1];
                    string storedHash = parts[2];

                    if (storedUsername.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return storedHash.Equals(clsCrypto.HashPassword(password, salt));
                    }
                }
            }

            return false;
        }
    }
}