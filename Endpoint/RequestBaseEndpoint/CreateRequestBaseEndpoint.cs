using Suntravel.Data.Models;
using FastEndpoints;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;
using Suntravel.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Services.EmailServices;
using Suntravel.Services.EmailServices.DTOs;
using Utils.Options;
using Microsoft.Extensions.Options;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;


namespace Suntravel.Endpoint.RequestBaseEndpoint
{
    [RequirePermission("CreateRequestBasePermission", "requestbases", PermissionType.Create, 
                  Description = "Crear nuevos RequestBase")]
    public class CreateRequestBaseEndpoint(SuntravelDbContext dbContext, IEmailService emailService, IOptions<EmailOptions> emailOptions, PermissionChecker permissionChecker) :
    Endpoint<CreateRequestBaseRequest, Results<Ok<CreateRequestBaseResponse>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/requestbase/create");
            Description(x => x
                .WithName("CreateRequestBase")
                .WithSummary("Creates a new RequestBase")
                .Produces<CreateRequestBaseResponse>()
                .ProducesProblem(409)
                .Produces<string>(StatusCodes.Status409Conflict));
        }

        public override async Task<Results<Ok<CreateRequestBaseResponse>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
         ExecuteAsync(CreateRequestBaseRequest req, CancellationToken ct)
        {

            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "CreateRequestBasePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.LastName) || string.IsNullOrWhiteSpace(req.Email))
            {
                ThrowError("Los campos Name, LastName y Email son obligatorios.");
            }
            
            var service = await dbContext.Services.Where(s => s.Id == req.ServiceId).SingleOrDefaultAsync(ct);
            
            if(service == null)
                ThrowError("No service with the specified id.");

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
                ServiceId = requestBase.ServiceId,
                Observations = requestBase.Observations,
                Phone = requestBase.Phone
            });
        }
    }
}
