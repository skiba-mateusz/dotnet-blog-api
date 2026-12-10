using System.Security.Cryptography;

namespace Blog.Services.Identity;

public class HashService : IHashService
{
    public string Hash(string password)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(password);
            byte[] hashedBytes = md5.ComputeHash(bytes);
            return Convert.ToHexString(hashedBytes);
        }
    }
}
