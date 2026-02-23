using System;
using System.Security.Cryptography;
using System.Text;


namespace PatternLock.WinUI.Security
{
    public static class PatternHasher
    {
        public static string HashPattern(string pattern)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(pattern);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }

        // Prevent timing attacks
        public static bool ConstantTimeEquals(string a, string b)
        {
            if (a.Length != b.Length) return false;

            int result = 0;
            for (int i = 0; i < a.Length; i++)
                result |= a[i] ^ b[i];

            return result == 0;
        }
    }
}
