using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Suntravel.Data;
using Suntravel.Data.Models.Users;

namespace Suntravel.Services.UserProfile
{
    public class UserProfileService
    {
        private readonly SuntravelDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public UserProfileService(SuntravelDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        public async Task<(bool Success, string Message, User? User)> UpdateProfileAsync(int userId, string firstName, string lastName, string? phoneNumber, string email, CancellationToken ct)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user == null)
            {
                return (false, "Usuario no encontrado", null);
            }

            var emailChanged = !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase);

            // Si el email cambió, verificar que no exista otro usuario con ese email
            if (emailChanged)
            {
                var exists = await _dbContext.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.Id != userId, ct);
                if (exists)
                {
                    return (false, "Ya existe un usuario con este email", null);
                }
            }

            user.FirstName = firstName.Trim();
            user.LastName = lastName.Trim();
            user.PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
            user.Email = email.Trim().ToLower();

            if (emailChanged)
            {
                user.EmailVerified = false;
            }

            await _dbContext.SaveChangesAsync(ct);

            return (true, emailChanged ? "Perfil actualizado. Verifica tu nuevo correo." : "Perfil actualizado.", user);
        }

        public string GenerateEmailVerificationToken(User user, DateTime? nowUtc = null)
        {
            // Token HMAC firmado con clave de appsettings, contiene userId|email|exp
            var secret = _configuration["Auth:EmailVerificationKey"] ?? _configuration["Auth:SecretKey"] ?? "fallback-secret";
            var issuedAt = (nowUtc ?? DateTime.UtcNow);
            var expiresAt = issuedAt.AddHours(24);
            var payload = $"{user.Id}|{user.Email}|{expiresAt:o}";
            var signature = ComputeHmacSha256(payload, secret);
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{payload}|{signature}"));
            return token;
        }

        public async Task<(bool Success, string Message)> VerifyEmailTokenAsync(string token, CancellationToken ct)
        {
            try
            {
                var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(token));
                var parts = decoded.Split('|');
                if (parts.Length != 4)
                {
                    return (false, "Token inválido");
                }

                var userIdStr = parts[0];
                var email = parts[1];
                var expiresAtStr = parts[2];
                var signature = parts[3];

                var secret = _configuration["Auth:EmailVerificationKey"] ?? _configuration["Auth:SecretKey"] ?? "fallback-secret";
                var payload = $"{userIdStr}|{email}|{expiresAtStr}";
                var expectedSignature = ComputeHmacSha256(payload, secret);
                if (!TimeConstantEquals(signature, expectedSignature))
                {
                    return (false, "Firma inválida");
                }

                if (!int.TryParse(userIdStr, out var userId))
                {
                    return (false, "Token inválido");
                }

                if (!DateTime.TryParse(expiresAtStr, out var expiresAt) || DateTime.UtcNow > expiresAt.ToUniversalTime())
                {
                    return (false, "Token expirado");
                }

                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Email == email, ct);
                if (user == null)
                {
                    return (false, "Usuario no encontrado");
                }

                user.EmailVerified = true;
                await _dbContext.SaveChangesAsync(ct);
                return (true, "Correo verificado correctamente");
            }
            catch
            {
                return (false, "Token inválido");
            }
        }

        private static string ComputeHmacSha256(string data, string secret)
        {
            var key = Encoding.UTF8.GetBytes(secret);
            using var hmac = new HMACSHA256(key);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(hash);
        }

        private static bool TimeConstantEquals(string a, string b)
        {
            var ba = Encoding.UTF8.GetBytes(a);
            var bb = Encoding.UTF8.GetBytes(b);
            if (ba.Length != bb.Length) return false;
            var result = 0;
            for (var i = 0; i < ba.Length; i++) result |= ba[i] ^ bb[i];
            return result == 0;
        }
    }
}


