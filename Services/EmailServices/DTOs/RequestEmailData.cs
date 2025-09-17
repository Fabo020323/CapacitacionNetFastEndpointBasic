using Suntravel.Data.Models;

namespace Suntravel.Services.EmailServices.DTOs
{
    /// <summary>
    /// DTO para envío de datos de solicitud por correo electrónico
    /// </summary>
    public class RequestEmailData
    {
        /// <summary>
        /// Datos de la solicitud a enviar
        /// </summary>
        public RequestBase Request { get; set; } = null!;

        /// <summary>
        /// Email del destinatario
        /// </summary>
        public string ToEmail { get; set; } = string.Empty;

        /// <summary>
        /// Lista de emails de destinatarios (para envío múltiple)
        /// </summary>
        public List<string> ToEmails { get; set; } = new List<string>();

        /// <summary>
        /// Asunto personalizado del correo (opcional)
        /// </summary>
        public string? CustomSubject { get; set; }

        /// <summary>
        /// Mensaje adicional personalizado (opcional)
        /// </summary>
        public string? CustomMessage { get; set; }

        /// <summary>
        /// Lista de rutas de archivos adjuntos adicionales
        /// </summary>
        public List<string> AdditionalAttachments { get; set; } = new List<string>();

        /// <summary>
        /// Indica si el envío es a múltiples destinatarios
        /// </summary>
        public bool IsMultipleRecipients => ToEmails.Any();

        /// <summary>
        /// Genera el asunto por defecto si no se proporciona uno personalizado
        /// </summary>
        public string GetSubject()
        {
            if (!string.IsNullOrEmpty(CustomSubject))
                return CustomSubject;

            return $"Nueva Solicitud de Viaje - {Request.Name} {Request.LastName}";
        }

        /// <summary>
        /// Genera el cuerpo del mensaje con los datos de la solicitud
        /// </summary>
        public string GetBody()
        {
            var customMessage = !string.IsNullOrEmpty(CustomMessage) ? $"{CustomMessage}\n\n" : "";
            
            return $@"{customMessage}Se ha recibido una nueva solicitud de viaje con los siguientes datos:

INFORMACIÓN DEL CLIENTE:
• Nombre: {Request.Name} {Request.LastName}
• Email: {Request.Email}
• Teléfono: {Request.Phone ?? "No proporcionado"}

DETALLES DEL VIAJE:
• Fecha de viaje: {Request.DateOfJourney:dd/MM/yyyy}
• Número de personas: {Request.NumberOfPeople}
• Observaciones: {Request.Observations ?? "Sin observaciones"}

Fecha de solicitud: {DateTime.UtcNow:dd/MM/yyyy HH:mm} UTC

---
Este es un mensaje automático del sistema SunTravels.";
        }

        /// <summary>
        /// Genera el cuerpo del mensaje en HTML
        /// </summary>
        public string GetHtmlBody()
        {
            var customMessage = !string.IsNullOrEmpty(CustomMessage) ? $"<p>{CustomMessage}</p>" : "";
            
            return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>Nueva Solicitud de Viaje</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #2c3e50; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 20px; }}
        .section {{ margin-bottom: 20px; }}
        .label {{ font-weight: bold; color: #2c3e50; }}
        .footer {{ background-color: #34495e; color: white; padding: 10px; text-align: center; font-size: 12px; }}
        .highlight {{ background-color: #e8f4f8; padding: 10px; border-left: 4px solid #3498db; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>🌴 Nueva Solicitud de Viaje</h1>
        </div>
        <div class=""content"">
            {customMessage}
            <div class=""section"">
                <h2>👤 Información del Cliente</h2>
                <p><span class=""label"">Nombre:</span> {Request.Name} {Request.LastName}</p>
                <p><span class=""label"">Email:</span> {Request.Email}</p>
                <p><span class=""label"">Teléfono:</span> {Request.Phone ?? "No proporcionado"}</p>
            </div>
            <div class=""section"">
                <h2>✈️ Detalles del Viaje</h2>
                <p><span class=""label"">Fecha de viaje:</span> {Request.DateOfJourney:dd/MM/yyyy}</p>
                <p><span class=""label"">Número de personas:</span> {Request.NumberOfPeople}</p>
                <div class=""highlight"">
                    <p><span class=""label"">Observaciones:</span></p>
                    <p>{Request.Observations ?? "Sin observaciones"}</p>
                </div>
            </div>
            <div class=""section"">
                <p><span class=""label"">Fecha de solicitud:</span> {DateTime.UtcNow:dd/MM/yyyy HH:mm} UTC</p>
            </div>
        </div>
        <div class=""footer"">
            <p>Este es un mensaje automático del sistema SunTravels</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
