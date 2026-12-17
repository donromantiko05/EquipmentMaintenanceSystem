using System.Security.Cryptography;

namespace EquipCheckoutMaintenance_System.Utilities
{
    // BISAYA: Dili gyud i-save ang tinuod nga password. Ang hash ug salt ra ang naa sa database.
    /// <summary>
    /// Hashes passwords with PBKDF2 (SHA-256) and a random salt.
    /// The plain password is never stored, only the hash and the salt.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;      // bytes, matches Users.PasswordSalt
        private const int HashSize = 32;      // bytes, matches Users.PasswordHash
        private const int Iterations = 100000;

        /// <summary>Makes a new random salt and the hash of the password with it.</summary>
        public static byte[] HashPassword(string password, out byte[] salt)
        {
            salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            return ComputeHash(password, salt);
        }

        /// <summary>True if the password produces the stored hash with the stored salt.</summary>
        public static bool Verify(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (password == null || storedHash == null || storedSalt == null)
            {
                return false;
            }

            byte[] hash = ComputeHash(password, storedSalt);
            return AreEqual(hash, storedHash);
        }

        private static byte[] ComputeHash(string password, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        /// <summary>
        /// Compares every byte even after a difference is found, so the time taken
        /// does not reveal how much of the hash was right.
        /// </summary>
        private static bool AreEqual(byte[] first, byte[] second)
        {
            if (first.Length != second.Length)
            {
                return false;
            }

            int difference = 0;
            for (int i = 0; i < first.Length; i++)
            {
                difference |= first[i] ^ second[i];
            }

            return difference == 0;
        }
    }
}
