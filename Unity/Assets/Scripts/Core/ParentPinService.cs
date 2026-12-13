using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace EmirAli.Kesif
{
    // PIN material is salted and hashed; the PIN itself is never written to disk.
    public sealed class ParentPinService
    {
        [Serializable]
        private sealed class PinRecord
        {
            public int schemaVersion = 1;
            public string salt;
            public string hash;
        }

        private readonly string filePath = Path.Combine(
            Application.persistentDataPath, "parent", "pin.json");

        public bool IsConfigured()
        {
            try { return File.Exists(filePath); }
            catch { return false; }
        }

        public bool SetPin(string pin)
        {
            if (string.IsNullOrEmpty(pin) || pin.Length < 4 || pin.Length > 8)
                return false;
            foreach (char c in pin)
                if (c < '0' || c > '9') return false;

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
                string temp = filePath + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(record, true), Encoding.UTF8);
                if (File.Exists(filePath)) File.Delete(filePath);
                File.Move(temp, filePath);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("Parent PIN could not be saved: " + e.Message);
                return false;
            }
        }

        public bool Verify(string pin)
        {
            try
            {
                if (!File.Exists(filePath)) return false;
                var record = JsonUtility.FromJson<PinRecord>(File.ReadAllText(filePath, Encoding.UTF8));
                if (record == null || record.schemaVersion != 1 ||
                    string.IsNullOrEmpty(record.salt) || string.IsNullOrEmpty(record.hash))
                    return false;
                byte[] salt = Convert.FromBase64String(record.salt);
                byte[] actual = Convert.FromBase64String(Hash(salt, pin ?? ""));
                byte[] expected = Convert.FromBase64String(record.hash);
                if (actual.Length != expected.Length) return false;
                int diff = 0;
                for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
            catch (Exception e)
            {
                Debug.LogError("Parent PIN verification failed: " + e.Message);
                return false;
            }
        }

        private static string Hash(byte[] salt, string pin)
        {
            byte[] input = new byte[salt.Length + Encoding.UTF8.GetByteCount(pin)];
            Buffer.BlockCopy(salt, 0, input, 0, salt.Length);
            Buffer.BlockCopy(Encoding.UTF8.GetBytes(pin), 0, input, salt.Length, input.Length - salt.Length);
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(input));
        }
    }
}