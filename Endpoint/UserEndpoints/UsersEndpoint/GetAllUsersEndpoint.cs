using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersRequest;
using Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersResponse;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Extensions;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint
{
    /// <summary>
    /// Endpoint para obtener todos los usuarios con filtros y paginación
    /// Aplica principios SOLID:
    /// - SRP: Responsabilidad única de listar usuarios
    /// - OCP: Extensible mediante filtros
    /// - DIP: Depende de abstracciones (DbContext)
    /// </summary>
    [RequirePermission("GetAllUsersPermission", "users", PermissionType.ViewAll,
                      Description = "Obtener lista de usuarios")]
    public class GetAllUsersEndpoint(SuntravelDbContext dbContext) :
        Endpoint<GetAllUsersRequest, Results<Ok<PaginatedResponse<GetAllUsersResponse>>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/users");
            Summary(s =>
            {
                s.Summary = "Obtener todos los usuarios";
                s.Description = "Obtiene una lista paginada de usuarios con filtros avanzados. " +
                               "Valores por defecto: Page=1, PageSize=10. " +
                               "Filtros disponibles: búsqueda general, nombre, apellido, email, teléfono, " +
                               "estado activo, verificación de email, rol, fechas de creación y último login.";
                s.Response<Ok<PaginatedResponse<GetAllUsersResponse>>>(200, "Lista de usuarios obtenida exitosamente");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<PaginatedResponse<GetAllUsersResponse>>, UnauthorizedHttpResult>> ExecuteAsync(
            GetAllUsersRequest request,
            CancellationToken ct)
        {
            // Aplicar principio de responsabilidad única: método separado para construir query
            var usersQuery = BuildUsersQuery(request);

            // Aplicar filtros de búsqueda
            usersQuery = ApplySearchFilters(usersQuery, request);

            // Aplicar filtros específicos
            usersQuery = ApplySpecificFilters(usersQuery, request);

            // Obtener total de registros antes de paginación
            var totalCount = await usersQuery.CountAsync(ct);

            // Aplicar paginación y ordenamiento
            var users = await ApplyPaginationAndSorting(usersQuery, request, ct);

            // Mapear a DTOs de respuesta
            var responseData = MapToResponse(users);

            return TypedResults.Ok(new PaginatedResponse<GetAllUsersResponse>
            {
                Data = responseData,
                Page = request.Page ?? 1,
                PageSize = request.PageSize ?? 10,
                TotalCount = totalCount
            });
        }

        /// <summary>
        /// Construye la query base con las relaciones necesarias
        /// </summary>
        private IQueryable<User> BuildUsersQuery(GetAllUsersRequest request)
        {
            return dbContext.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .AsNoTracking();
        }

        /// <summary>
        /// Aplica filtros de búsqueda general
        /// </summary>
        private IQueryable<User> ApplySearchFilters(IQueryable<User> query, GetAllUsersRequest request)
        {
            if (string.IsNullOrEmpty(request.Search))
                return query;

            var search = request.Search.ToLower();
            return query.Where(u => 
                u.FirstName.ToLower().Contains(search) ||
                u.LastName.ToLower().Contains(search) ||
                u.Email.ToLower().Contains(search) ||
                (u.PhoneNumber != null && u.PhoneNumber.ToLower().Contains(search)));
        }

        /// <summary>
        /// Aplica filtros específicos por campo
        /// </summary>
        private IQueryable<User> ApplySpecificFilters(IQueryable<User> query, GetAllUsersRequest request)
        {
            return query
                .Where(u => request.FirstName == null || u.FirstName.ToLower().Contains(request.FirstName.ToLower()))
                .Where(u => request.LastName == null || u.LastName.ToLower().Contains(request.LastName.ToLower()))
                .Where(u => request.Email == null || u.Email.ToLower().Contains(request.Email.ToLower()))
                .Where(u => request.PhoneNumber == null || (u.PhoneNumber != null && u.PhoneNumber.ToLower().Contains(request.PhoneNumber.ToLower())))
                .Where(u => request.IsActive == null || u.IsActive == request.IsActive)
                .Where(u => request.EmailVerified == null || u.EmailVerified == request.EmailVerified)
                .Where(u => request.RoleId == null || u.UserRoles.Any(ur => ur.RoleId == request.RoleId))
                .Where(u => request.CreatedFrom == null || u.CreatedAt >= request.CreatedFrom)
                .Where(u => request.CreatedTo == null || u.CreatedAt <= request.CreatedTo)
                .Where(u => request.LastLoginFrom == null || (u.LastLoginAt != null && u.LastLoginAt >= request.LastLoginFrom))
                .Where(u => request.LastLoginTo == null || (u.LastLoginAt != null && u.LastLoginAt <= request.LastLoginTo));
        }

        /// <summary>
        /// Aplica paginación y ordenamiento
        /// </summary>
        private async Task<IEnumerable<User>> ApplyPaginationAndSorting(
            IQueryable<User> query, 
            GetAllUsersRequest request, 
            CancellationToken ct)
        {
            var usersList = await query.ToListAsync(ct);
            
            return usersList
                .OrderByProperty(request.SortBy ?? "CreatedAt", request.IsDescending ?? true)
                .PaginatePage(request.Page ?? 1, request.PageSize ?? 10);
        }

        /// <summary>
        /// Mapea las entidades User a DTOs de respuesta
        /// </summary>
        private IEnumerable<GetAllUsersResponse> MapToResponse(IEnumerable<User> users)
        {
            return users.Select(u => new GetAllUsersResponse
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                FullName = u.FullName,
                PhoneNumber = u.PhoneNumber,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt,
                IsActive = u.IsActive,
                EmailVerified = u.EmailVerified,
                Roles = u.UserRoles.Select(ur => new UserRoleInfo
                {
                    Id = ur.Role.Id,
                    Name = ur.Role.Name,
                    Description = ur.Role.Description,
                    IsActive = ur.Role.IsActive
                }).ToList(),
                RolesCount = u.UserRoles.Count
            });
        }
    }
}
