using System.Security.Cryptography;
using System.Text;

namespace BitKovacsAPI.Auth
{
    public static class PasswordHandler
    {
        public static byte[] CreatePasswordHash(string password)
        {
            var pass = Encoding.UTF8.GetBytes(password);
            return SHA256.HashData(pass);
        }

        public static bool VerifyPasswordHash(string password, byte[] storedHash)
        {
            var pass = Encoding.UTF8.GetBytes(password);
            var computedHash = SHA256.HashData(pass);
            return computedHash.SequenceEqual(storedHash);
        }
    }
}
