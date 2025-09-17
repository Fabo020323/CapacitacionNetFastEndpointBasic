using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Suntravel.Data;
using Suntravel.Data.Models.Users;
using Suntravel.Services.EmailServices;
using Suntravel.Services.EmailServices.DTOs;
using Utils.Options;

namespace Suntravel.Services.EmailVerificationService
{
    /// <summary>
    /// Servicio de verificación de email
    /// Aplica principios SOLID:
    /// - SRP: Responsabilidad única de verificación de email
    /// - OCP: Extensible mediante herencia o composición
    /// - LSP: Implementa correctamente la interfaz IEmailVerificationService
    /// - ISP: Interfaz específica para funcionalidades de verificación
    /// - DIP: Depende de abstracciones (ILogger, IEmailService, IOptions)
    /// </summary>
    public class EmailVerificationService : IEmailVerificationService
    {
        private readonly SuntravelDbContext _dbContext;
        private readonly IEmailService _emailService;
        private readonly ILogger<EmailVerificationService> _logger;
        private readonly EmailOptions _emailOptions;

        public EmailVerificationService(
            SuntravelDbContext dbContext,
            IEmailService emailService,
            ILogger<EmailVerificationService> logger,
            IOptions<EmailOptions> emailOptions)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _emailOptions = emailOptions?.Value ?? throw new ArgumentNullException(nameof(emailOptions));
        }

        /// <summary>
        /// Genera un token de verificación para un usuario
        /// </summary>
        public async Task<EmailVerificationToken> GenerateVerificationTokenAsync(int userId)
        {
            try
            {
                // Invalidar tokens existentes del usuario
                var existingTokens = await _dbContext.EmailVerificationTokens
                    .Where(t => t.UserId == userId && !t.IsUsed)
                    .ToListAsync();

                foreach (var token in existingTokens)
                {
                    token.IsUsed = true;
                    token.UsedAt = DateTime.UtcNow;
                }

                // Generar nuevo token
                var newToken = new EmailVerificationToken
                {
                    UserId = userId,
                    Token = GenerateSecureToken(),
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddHours(24), // Token válido por 24 horas
                    IsUsed = false
                };

                _dbContext.EmailVerificationTokens.Add(newToken);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Token de verificación generado para usuario {UserId}", userId);
                return newToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar token de verificación para usuario {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Verifica un token de verificación
        /// </summary>
        public async Task<bool> VerifyTokenAsync(string token)
        {
            try
            {
                var verificationToken = await _dbContext.EmailVerificationTokens
                    .Include(t => t.User)
                    .FirstOrDefaultAsync(t => t.Token == token);

                if (verificationToken == null)
                {
                    _logger.LogWarning("Token de verificación no encontrado: {Token}", token);
                    return false;
                }

                if (!verificationToken.IsValid)
                {
                    _logger.LogWarning("Token de verificación inválido o expirado: {Token}", token);
                    return false;
                }

                // Marcar token como usado
                verificationToken.IsUsed = true;
                verificationToken.UsedAt = DateTime.UtcNow;

                // Marcar usuario como verificado
                verificationToken.User.EmailVerified = true;

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Usuario {UserId} verificado exitosamente con token {Token}", 
                    verificationToken.UserId, token);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar token: {Token}", token);
                return false;
            }
        }

        /// <summary>
        /// Envía email de verificación a un usuario
        /// </summary>
        public async Task<bool> SendVerificationEmailAsync(int userId)
        {
            try
            {
                var user = await _dbContext.Users.FindAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("Usuario no encontrado para envío de verificación: {UserId}", userId);
                    return false;
                }

                // Generar token de verificación
                var token = await GenerateVerificationTokenAsync(userId);

                // Crear email de verificación
                var emailRequest = CreateVerificationEmailRequest(user, token);

                // Enviar email
                var result = await _emailService.SendEmailAsync(emailRequest);

                if (result)
                {
                    _logger.LogInformation("Email de verificación enviado a {Email}", user.Email);
                }
                else
                {
                    _logger.LogError("Error al enviar email de verificación a {Email}", user.Email);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar email de verificación para usuario {UserId}", userId);
                return false;
            }
        }

        /// <summary>
        /// Reenvía email de verificación a un usuario
        /// </summary>
        public async Task<bool> ResendVerificationEmailAsync(int userId)
        {
            try
            {
                var user = await _dbContext.Users.FindAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("Usuario no encontrado para reenvío de verificación: {UserId}", userId);
                    return false;
                }

                if (user.EmailVerified)
                {
                    _logger.LogWarning("Usuario {UserId} ya está verificado, no se puede reenviar", userId);
                    return false;
                }

                // Generar nuevo token
                var token = await GenerateVerificationTokenAsync(userId);

                // Crear email de verificación
                var emailRequest = CreateVerificationEmailRequest(user, token);

                // Enviar email
                var result = await _emailService.SendEmailAsync(emailRequest);

                if (result)
                {
                    _logger.LogInformation("Email de verificación reenviado a {Email}", user.Email);
                }
                else
                {
                    _logger.LogError("Error al reenviar email de verificación a {Email}", user.Email);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al reenviar email de verificación para usuario {UserId}", userId);
                return false;
            }
        }

        /// <summary>
        /// Valida si un token existe y es válido
        /// </summary>
        public async Task<bool> IsTokenValidAsync(string token)
        {
            try
            {
                var verificationToken = await _dbContext.EmailVerificationTokens
                    .FirstOrDefaultAsync(t => t.Token == token);

                return verificationToken?.IsValid ?? false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar token: {Token}", token);
                return false;
            }
        }

        /// <summary>
        /// Limpia tokens expirados de la base de datos
        /// </summary>
        public async Task<int> CleanupExpiredTokensAsync()
        {
            try
            {
                var expiredTokens = await _dbContext.EmailVerificationTokens
                    .Where(t => t.ExpiresAt < DateTime.UtcNow)
                    .ToListAsync();

                _dbContext.EmailVerificationTokens.RemoveRange(expiredTokens);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Se eliminaron {Count} tokens expirados", expiredTokens.Count);
                return expiredTokens.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al limpiar tokens expirados");
                return 0;
            }
        }

        /// <summary>
        /// Obtiene el usuario asociado a un token
        /// </summary>
        public async Task<User?> GetUserByTokenAsync(string token)
        {
            try
            {
                var verificationToken = await _dbContext.EmailVerificationTokens
                    .Include(t => t.User)
                    .FirstOrDefaultAsync(t => t.Token == token);

                return verificationToken?.User;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario por token: {Token}", token);
                return null;
            }
        }

        #region Private Methods

        /// <summary>
        /// Genera un token seguro para verificación
        /// </summary>
        private string GenerateSecureToken()
        {
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            var bytes = new byte[32];
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").Replace("=", "");
        }

        /// <summary>
        /// Crea la solicitud de email de verificación
        /// </summary>
        private EmailRequest CreateVerificationEmailRequest(User user, EmailVerificationToken token)
        {
            var verificationUrl = $"{_emailOptions.CompanyEmail}/verify-email?token={token.Token}";
            
            return new EmailRequest
            {
                FromName = "SunTravels",
                FromEmail = _emailOptions.CompanyEmail,
                ToName = user.FullName,
                ToEmail = user.Email,
                Subject = "Verifica tu cuenta de SunTravels",
                Body = GetVerificationEmailText(user, verificationUrl),
                HtmlBody = GetVerificationEmailHtml(user, verificationUrl)
            };
        }

        /// <summary>
        /// Genera el contenido de texto del email de verificación
        /// </summary>
        private string GetVerificationEmailText(User user, string verificationUrl)
        {
            return $@"¡Hola {user.FirstName}!

¡Bienvenido a SunTravels! 🏖️

Para completar tu registro y verificar tu cuenta, por favor haz clic en el siguiente enlace:

{verificationUrl}

Este enlace será válido por 24 horas.

Si no creaste una cuenta en SunTravels, puedes ignorar este email.

¡Gracias por elegirnos para tus próximas aventuras!

El equipo de SunTravels
---
Este es un mensaje automático, por favor no respondas a este email.";
        }

        /// <summary>
        /// Genera el contenido HTML del email de verificación
        /// </summary>
        private string GetVerificationEmailHtml(User user, string verificationUrl)
        {
            return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>Verifica tu cuenta - SunTravels</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #2c3e50, #3498db); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .button {{ display: inline-block; background: linear-gradient(135deg, #e74c3c, #c0392b); color: white; padding: 15px 30px; text-decoration: none; border-radius: 25px; font-weight: bold; margin: 20px 0; }}
        .button:hover {{ background: linear-gradient(135deg, #c0392b, #a93226); }}
        .footer {{ background-color: #34495e; color: white; padding: 20px; text-align: center; font-size: 12px; border-radius: 0 0 10px 10px; }}
        .highlight {{ background-color: #e8f4f8; padding: 15px; border-left: 4px solid #3498db; margin: 20px 0; }}
        .emoji {{ font-size: 24px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1><span class=""emoji"">🏖️</span> ¡Bienvenido a SunTravels!</h1>
        </div>
        <div class=""content"">
            <h2>¡Hola {user.FirstName}!</h2>
            <p>¡Estamos emocionados de tenerte como parte de la familia SunTravels! 🌴</p>
            
            <div class=""highlight"">
                <p><strong>Para completar tu registro y verificar tu cuenta, por favor haz clic en el botón de abajo:</strong></p>
            </div>
            
            <div style=""text-align: center;"">
                <a href=""{verificationUrl}"" class=""button"">✅ Verificar mi cuenta</a>
            </div>
            
            <p><strong>Este enlace será válido por 24 horas.</strong></p>
            
            <p>Si no puedes hacer clic en el botón, copia y pega este enlace en tu navegador:</p>
            <p style=""word-break: break-all; background-color: #ecf0f1; padding: 10px; border-radius: 5px;"">{verificationUrl}</p>
            
            <div class=""highlight"">
                <p><strong>¿No creaste una cuenta en SunTravels?</strong></p>
                <p>Si no solicitaste este registro, puedes ignorar este email de forma segura.</p>
            </div>
            
            <p>¡Gracias por elegirnos para tus próximas aventuras! ✈️</p>
            <p>El equipo de SunTravels</p>
        </div>
        <div class=""footer"">
            <p>Este es un mensaje automático, por favor no respondas a este email.</p>
            <p>© 2025 SunTravels. Todos los derechos reservados.</p>
        </div>
    </div>
</body>
</html>";
        }

        #endregion
    }
}
