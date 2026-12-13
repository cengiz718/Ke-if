using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace EmirAli.Kesif
{
    // Salted PBKDF2-SHA256 parent PIN storage. The PIN is never stored in plain text.
    public sealed class ParentPinService
    {
        private const int Iterations = 100000;

        [Serializable]
        private sealed class PinRecord
        {
            public int schemaVersion = 2;
            public string salt;
            public string hash;
            public int iterations = Iterations;
        }

        private string FilePath => Path.Combine(
            Application.persistentDataPath, "parent", "pin.json");

        public bool IsConfigured()
        {
            try { return File.Exists(FilePath); }
            catch { return false; }
        }

        public bool SetPin(string pin)
        {
            if (!IsValidPin(pin)) return false;
            string filePath = FilePath;
            string temporary = filePath + ".tmp";
            string backup = filePath + ".bak";
            try
            {
                byte[] salt = new byte[16];
                using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
                var record = new PinRecord
                {
                    salt = Convert.ToBase64String(salt),
                    hash = Hash(salt, pin)
                };
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                if (File.Exists(temporary)) File.Delete(temporary);
                File.WriteAllText(temporary, JsonUtility.ToJson(record, true), Encoding.UTF8);

                if (File.Exists(backup)) File.Delete(backup);
                if (File.Exists(filePath)) File.Move(filePath, backup);
                File.Move(temporary, filePath);
                if (File.Exists(backup)) File.Delete(backup);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("Parent PIN could not be saved: " + e.Message);
                try
                {
                    if (!File.Exists(filePath) && File.Exists(backup)) File.Move(backup, filePath);
                    if (File.Exists(temporary)) File.Delete(temporary);
                }
                catch { }
                return false;
            }
        }

        public bool Verify(string pin)
        {
            if (!IsValidPin(pin)) return false;
            try
            {
                string filePath = FilePath;
                if (!File.Exists(filePath)) return false;
                var record = JsonUtility.FromJson<PinRecord>(File.ReadAllText(filePath, Encoding.UTF8));
                if (record == null || (record.schemaVersion != 1 && record.schemaVersion != 2) ||
                    string.IsNullOrEmpty(record.salt) || string.IsNullOrEmpty(record.hash))
                    return false;

                byte[] salt = Convert.FromBase64String(record.salt);
                // Version 1 used PBKDF2-HMAC-SHA1 with 12,000 iterations.
                bool legacy = record.schemaVersion == 1;
                if (!legacy && (record.iterations < 50000 || record.iterations > 500000))
                    return false;
                byte[] actual = Convert.FromBase64String(legacy
                    ? HashLegacy(salt, pin)
                    : Hash(salt, pin, record.iterations));
                byte[] expected = Convert.FromBase64String(record.hash);
                bool valid = Matches(actual, expected);
                if (!valid && legacy)
                    valid = Matches(Convert.FromBase64String(HashLegacySha256(salt, pin)), expected);
                if (valid && legacy) SetPin(pin); // Upgrade legacy records after successful authentication.
                return valid;
            }
            catch (Exception e)
            {
                Debug.LogError("Parent PIN verification failed: " + e.Message);
                return false;
            }
        }

        private static bool IsValidPin(string pin)
        {
            if (string.IsNullOrEmpty(pin) || pin.Length < 4 || pin.Length > 8) return false;
            foreach (char c in pin) if (c < '0' || c > '9') return false;
            return true;
        }

        private static bool Matches(byte[] actual, byte[] expected)
        {
            if (actual == null || expected == null || actual.Length != expected.Length) return false;
            int diff = 0;
            for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
            return diff == 0;
        }

        private static string HashLegacySha256(byte[] salt, string pin)
        {
            byte[] pinBytes = Encoding.UTF8.GetBytes(pin ?? "");
            byte[] input = new byte[salt.Length + pinBytes.Length];
            Buffer.BlockCopy(salt, 0, input, 0, salt.Length);
            Buffer.BlockCopy(pinBytes, 0, input, salt.Length, pinBytes.Length);
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(input));
        }

        private static string HashLegacy(byte[] salt, string pin)
        {
            using (var derive = new Rfc2898DeriveBytes(pin ?? "", salt, 12000))
                return Convert.ToBase64String(derive.GetBytes(32));
        }

        private static string Hash(byte[] salt, string pin, int iterations = Iterations)
        {
            using (var derive = new Rfc2898DeriveBytes(
                pin ?? "", salt, iterations, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(derive.GetBytes(32));
        }
    }
}
