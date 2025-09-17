using Suntravel.Data.Models.Users;

namespace Suntravel.Services.EmailVerificationService
{
    /// <summary>
    /// Interfaz para el servicio de verificación de email
    /// Aplica principios SOLID:
    /// - DIP: Dependencia de abstracción, no de implementación concreta
    /// - ISP: Interfaz específica para funcionalidades de verificación de email
    /// </summary>
    public interface IEmailVerificationService
    {
        /// <summary>
        /// Genera un token de verificación para un usuario
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>Token de verificación generado</returns>
        Task<EmailVerificationToken> GenerateVerificationTokenAsync(int userId);

        /// <summary>
        /// Verifica un token de verificación
        /// </summary>
        /// <param name="token">Token a verificar</param>
        /// <returns>True si el token es válido y se verificó correctamente</returns>
        Task<bool> VerifyTokenAsync(string token);

        /// <summary>
        /// Envía email de verificación a un usuario
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>True si el email se envió correctamente</returns>
        Task<bool> SendVerificationEmailAsync(int userId);

        /// <summary>
        /// Reenvía email de verificación a un usuario
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>True si el email se reenvió correctamente</returns>
        Task<bool> ResendVerificationEmailAsync(int userId);

        /// <summary>
        /// Valida si un token existe y es válido
        /// </summary>
        /// <param name="token">Token a validar</param>
        /// <returns>True si el token es válido</returns>
        Task<bool> IsTokenValidAsync(string token);

        /// <summary>
        /// Limpia tokens expirados de la base de datos
        /// </summary>
        /// <returns>Número de tokens eliminados</returns>
        Task<int> CleanupExpiredTokensAsync();

        /// <summary>
        /// Obtiene el usuario asociado a un token
        /// </summary>
        /// <param name="token">Token de verificación</param>
        /// <returns>Usuario asociado al token o null si no existe</returns>
        Task<User?> GetUserByTokenAsync(string token);
    }
}
