using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Authorization;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Endpoint.DestinationEndpoints.DestinationResponse;
using Suntravel.Services.MinioService;
using Suntravel.Data.Models.Users;
using Suntravel.Data.Attributes;
namespace Suntravel.Endpoint.DestinationEndpoints
{
    public class GetByIdDestinationLandingEndpoint(SuntravelDbContext dbContext, IBlobServices blobService) :
        Endpoint<GetByIdDestinationRequest, Results<Ok<GetByIdDestinationResponse>, NotFound<string>, ProblemDetails>>
    {
        public override void Configure()
        {
            Get("/destination/{idGetByIdDestination}/get_by_id_landing");
            AllowAnonymous();
            Description(x => x
                .WithName("GetByIdDestinationLanding")
                .Produces<GetByIdDestinationResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError));
        }

        public override async Task<Results<Ok<GetByIdDestinationResponse>, NotFound<string>, ProblemDetails>>
            ExecuteAsync(GetByIdDestinationRequest request, CancellationToken ct)
        {
            var destination = await dbContext.Destinations
                .Include(d => d.DestinationTranslates)
                .ThenInclude(dt => dt.Language)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == request.IdGetByIdDestination && d.IsActive, ct);

            if (destination == null)
                return TypedResults.NotFound($"Destination with ID {request.IdGetByIdDestination} not found.");

            IEnumerable<DestinationTranslate> destinationsToMap;

            if (!string.IsNullOrEmpty(request.LanguageCode))
            {
                destinationsToMap = destination.DestinationTranslates!
                    .Where(dt => dt.Language != null)
                    .Where(dt => dt.Language.Code.Equals(request.LanguageCode, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                destinationsToMap = destination.DestinationTranslates;
            }

            if (!destinationsToMap.Any())
            {
                return TypedResults.NotFound($"No translations found for language '{request.LanguageCode}' in service {request.IdGetByIdDestination}.");
            }

            // Use Image
            var images = destination.Images == null ? null : await Task.WhenAll(
            destination.Images.Select(async img =>
                string.IsNullOrEmpty(img) || img.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                    ? img
                    : await blobService.PresignedGetUrl(img, ct)
            ));

            var principalImage = string.IsNullOrEmpty(destination.PrincipalImage) || destination.PrincipalImage.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                    ? destination.PrincipalImage : await blobService.PresignedGetUrl(destination.PrincipalImage, ct);

            return TypedResults.Ok(new GetByIdDestinationResponse
            {
                IdDestination = request.IdGetByIdDestination,
                PrincipalName = destination.PrincipalName,
                PrincipalImage = principalImage,
                Images = images.ToList(),
                IsActive = destination.IsActive,
                DestinationTraslateResponses = destinationsToMap.Select(dt => new GetByIdDestinationTraslateResponse
                {
                    Description = dt.Description,
                    IdTranslate = dt.Id,
                    LanguageCode = dt.Language.Code,
                    Name = dt.Name,
                    Curiosities = dt.Curiosities
                }).ToList(),

            });
        }
    }

    
}
