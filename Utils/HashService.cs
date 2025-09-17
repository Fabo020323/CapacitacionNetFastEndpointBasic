namespace Suntravel.Utils;

using System.Security.Cryptography;
using System.Text;

public interface IHashService
{
    string GenerateHash(string data);
    bool VerifyHash(string data, string hash);
}

public class HashService : IHashService
{
    private readonly string _secretKey;

    public HashService(IConfiguration configuration)
    {
        _secretKey = configuration["Hash:SecretKey"] ?? "fallback-secret-key-change-in-production";
    }

    public string GenerateHash(string data)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secretKey));
        var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToBase64String(hashBytes);
    }

    public bool VerifyHash(string data, string hash)
    {
        var computedHash = GenerateHash(data);
        return computedHash.Equals(hash);
    }
}