using Suntravel.Services.EmailServices.DTOs;

namespace Suntravel.Services.EmailServices
{
    /// <summary>
    /// Interfaz para el servicio de envío de correos electrónicos
    /// Aplica principios SOLID:
    /// - DIP: Dependencia de abstracción, no de implementación concreta
    /// - ISP: Interfaz específica para funcionalidades de email
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Envía un correo electrónico con mensaje y archivos adjuntos
        /// </summary>
        /// <param name="emailRequest">Datos del correo a enviar</param>
        /// <returns>True si el envío fue exitoso</returns>
        Task<bool> SendEmailAsync(EmailRequest emailRequest);

        /// <summary>
        /// Envía un correo electrónico a múltiples destinatarios
        /// </summary>
        /// <param name="emailRequest">Datos del correo a enviar</param>
        /// <returns>True si el envío fue exitoso</returns>
        Task<bool> SendEmailToMultipleRecipientsAsync(EmailRequest emailRequest);

        /// <summary>
        /// Envía los datos de una solicitud por correo electrónico
        /// </summary>
        /// <param name="requestEmailData">Datos de la solicitud a enviar</param>
        /// <returns>True si el envío fue exitoso</returns>
        Task<bool> SendRequestEmailAsync(RequestEmailData requestEmailData);

        /// <summary>
        /// Envía los datos de una solicitud a múltiples destinatarios
        /// </summary>
        /// <param name="requestEmailData">Datos de la solicitud a enviar</param>
        /// <returns>True si el envío fue exitoso</returns>
        Task<bool> SendRequestEmailToMultipleRecipientsAsync(RequestEmailData requestEmailData);

        /// <summary>
        /// Valida la configuración del servicio de email
        /// </summary>
        /// <returns>True si la configuración es válida</returns>
        Task<bool> ValidateConfigurationAsync();
    }
}
