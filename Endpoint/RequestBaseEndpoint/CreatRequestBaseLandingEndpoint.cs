using Suntravel.Data.Models;
using FastEndpoints;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;
using Suntravel.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Services.EmailServices;
using Suntravel.Services.EmailServices.DTOs;
using Utils.Options;
using Microsoft.Extensions.Options;

namespace Suntravel.Endpoint.RequestBaseEndpoint
{
    public class CreateRequestBaseLandingEndpoint(SuntravelDbContext dbContext, IEmailService emailService, IOptions<EmailOptions> emailOptions) :
    Endpoint<CreateRequestBaseRequest, Results<Ok<CreateRequestBaseResponse>, Conflict<string>, ProblemDetails>>
    {
        public override void Configure()
        {
            Post("/requestbase/create_landing");
            AllowAnonymous();
            Description(x => x
                .WithName("CreateRequestBaseLanding")
                .WithSummary("Creates a new RequestBase")
                .Produces<CreateRequestBaseResponse>()
                .ProducesProblem(409)
                .Produces<string>(StatusCodes.Status409Conflict));
        }

        public override async Task<Results<Ok<CreateRequestBaseResponse>, Conflict<string>, ProblemDetails>>
         ExecuteAsync(CreateRequestBaseRequest req, CancellationToken ct)
        {

            if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.LastName) || string.IsNullOrWhiteSpace(req.Email))
            {
                ThrowError("Los campos Name, LastName y Email son obligatorios.");
            }


            var requestBase = new RequestBase
            {
                Name = req.Name,
                LastName = req.LastName,
                Email = req.Email,
                Phone = req.Phone,
                Observations = req.Observations,
                DateOfJourney = DateTime.UtcNow,
                NumberOfPeople = req.NumberOfPeople,
                ServiceId = req.ServiceId
            };

            dbContext.RequestBases.Add(requestBase);
            await dbContext.SaveChangesAsync(ct);

            // Enviar notificación por correo electrónico
            try
            {
                var emailData = new RequestEmailData
                {
                    Request = requestBase,
                    ToEmail = emailOptions.Value.CompanyEmail,
                    ToEmails = emailOptions.Value.SupportEmails,
                    CustomSubject = $"Nueva Solicitud de Viaje - {requestBase.Name} {requestBase.LastName}",
                    CustomMessage = "Se ha recibido una nueva solicitud de viaje a través del sistema."
                };

                // Enviar a múltiples destinatarios si hay emails de soporte configurados
                if (emailData.IsMultipleRecipients)
                {
                    await emailService.SendRequestEmailToMultipleRecipientsAsync(emailData);
                }
                else
                {
                    await emailService.SendRequestEmailAsync(emailData);
                }
            }
            catch (Exception ex)
            {
                // Log del error pero no fallar la operación principal
                // En un sistema de producción, usar un logger apropiado
                Console.WriteLine($"Error al enviar notificación por correo: {ex.Message}");
            }

            return TypedResults.Ok(new CreateRequestBaseResponse
            {
                Id = requestBase.Id,
                Name = requestBase.Name,
                LastName = requestBase.LastName,
                DateOfJourney = requestBase.DateOfJourney,
                Email = requestBase.Email,
                NumberOfPeople = requestBase.NumberOfPeople,
                Observations = requestBase.Observations,
                Phone = requestBase.Phone,
                ServiceId = requestBase.ServiceId
            });
        }
    }
}
