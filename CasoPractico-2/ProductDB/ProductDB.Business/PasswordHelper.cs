using System;
using System.Security.Cryptography;
using System.Text;

namespace ProductDB.Business
{
    /// <summary>Hash SHA-256 en Base64 (mismo formato que ya tiene dbo.Users.PasswordHash).</summary>
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
            }
        }
    }
}
