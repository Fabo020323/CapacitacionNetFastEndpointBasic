using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersRequest;
using Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersResponse;
using Suntravel.Services.AuthServices;
using Suntravel.Utils.Extensions;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint
{
    public class CreateUserEndpoint(SuntravelDbContext dbContext, AuthService authService) :
        Endpoint<CreateUserRequest, Results<Ok<CreateUserResponse>, BadRequest<string>, NotFound<string>>>
    {
        public override void Configure()
        {
            Post("/users");
            Summary(s =>
            {
                s.Summary = "Crear un nuevo usuario";
                s.Description = "Crea un nuevo usuario en el sistema con uno o varios roles asignados";
                s.Response<Ok<CreateUserResponse>>(200, "Usuario creado exitosamente");
                s.Response<BadRequest<string>>(400, "Datos de entrada inválidos o email ya existe");
                s.Response<NotFound<string>>(404, "Uno o más roles no fueron encontrados");
            });
        }

        public override async Task<Results<Ok<CreateUserResponse>, BadRequest<string>, NotFound<string>>>
            ExecuteAsync(CreateUserRequest req, CancellationToken ct)
        {
            // 1. VALIDACIONES BÁSICAS
            if (string.IsNullOrWhiteSpace(req.Email))
            {
                return TypedResults.BadRequest("El email es requerido.");
            }

            if (string.IsNullOrWhiteSpace(req.Password))
            {
                return TypedResults.BadRequest("La contraseña es requerida.");
            }

            if (req.Password.Length < 6)
            {
                return TypedResults.BadRequest("La contraseña debe tener al menos 6 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(req.FirstName))
            {
                return TypedResults.BadRequest("El nombre es requerido.");
            }

            if (string.IsNullOrWhiteSpace(req.LastName))
            {
                return TypedResults.BadRequest("El apellido es requerido.");
            }

            if (req.RoleIds == null || !req.RoleIds.Any())
            {
                return TypedResults.BadRequest("Se debe asignar al menos un rol al usuario.");
            }

            // 2. VERIFICAR QUE EL EMAIL NO EXISTA
            var existingUser = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == req.Email.ToLower(), ct);

            if (existingUser != null)
            {
                return TypedResults.BadRequest("Ya existe un usuario con este email.");
            }

            // 3. VALIDAR QUE TODOS LOS ROLES EXISTAN
            var existingRoles = await dbContext.Roles
                .Where(r => req.RoleIds.Contains(r.Id))
                .ToListAsync(ct);

            if (existingRoles.Count != req.RoleIds.Count)
            {
                var missingRoleIds = req.RoleIds.Except(existingRoles.Select(r => r.Id)).ToList();
                return TypedResults.NotFound($"No se encontraron los roles con IDs: {string.Join(", ", missingRoleIds)}");
            }

            // 4. VERIFICAR QUE TODOS LOS ROLES ESTÉN ACTIVOS
            var inactiveRoles = existingRoles.Where(r => !r.IsActive).ToList();
            if (inactiveRoles.Any())
            {
                var inactiveRoleNames = string.Join(", ", inactiveRoles.Select(r => r.Name));
                return TypedResults.BadRequest($"Los siguientes roles están inactivos: {inactiveRoleNames}");
            }

            // 5. CREAR EL USUARIO
            var passwordHash = authService.HashPassword(req.Password);

            var user = new User
            {
                Email = req.Email.ToLower(),
                PasswordHash = passwordHash,
                FirstName = req.FirstName,
                LastName = req.LastName,
                PhoneNumber = StringValidationExtensions.IsValidString(req.PhoneNumber) ? req.PhoneNumber : null,
                IsActive = req.IsActive,
                EmailVerified = req.EmailVerified,
                CreatedAt = DateTime.UtcNow
            };

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync(ct);

            // 6. ASIGNAR LOS ROLES AL USUARIO
            var assignedAt = DateTime.UtcNow;
            var userRoles = req.RoleIds.Select(roleId => new UserRole
            {
                UserId = user.Id,
                RoleId = roleId,
                AssignedAt = assignedAt
            }).ToList();

            dbContext.UserRoles.AddRange(userRoles);
            await dbContext.SaveChangesAsync(ct);

            // 7. PREPARAR LA RESPUESTA
            var response = new CreateUserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                EmailVerified = user.EmailVerified,
                Roles = existingRoles.Select(role => new UserRoleDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description,
                    AssignedAt = assignedAt
                }).ToList()
            };

            return TypedResults.Ok(response);
        }
    }
}
