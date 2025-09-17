using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data.Models.Users;
using Suntravel.Data.Attributes;
using Suntravel.Services.AuthServices;
using FastEndpoints;

namespace Suntravel.Data.Seeders
{
    /// <summary>
    /// Seeder principal de la base de datos que auto-descubre permisos y crea el usuario SuperAdmin
    /// </summary>
    public static class DatabaseSeeder
    {
        /// <summary>
        /// Método principal que ejecuta todo el seeding de la base de datos
        /// </summary>
        public static async Task SeedDatabase(SuntravelDbContext context, AuthService authService)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            
            try
            {
                // 1. Auto-descubrir permisos desde los endpoints
                var discoveredPermissions = DiscoverPermissionsFromEndpoints();
                
                // 2. Crear/actualizar permisos en la base de datos
                await UpsertPermissions(context, discoveredPermissions);
                
                // 3. Crear SuperAdmin con todos los permisos
                await CreateSuperAdminWithAllPermissions(context, authService);
                
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Error durante el seeding de la base de datos: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Usa reflexión para encontrar todos los endpoints y extraer sus permisos requeridos
        /// </summary>
        private static List<PermissionDefinition> DiscoverPermissionsFromEndpoints()
        {
            var permissions = new List<PermissionDefinition>();
            
            // Obtener el assembly actual (tu aplicación compilada)
            var assembly = Assembly.GetExecutingAssembly();
            
            Console.WriteLine($"[SEEDER] Assembly: {assembly.GetName().Name}");
            
            // Obtener todos los tipos del assembly
            var allTypes = assembly.GetTypes();
            Console.WriteLine($"[SEEDER] Total de tipos en el assembly: {allTypes.Length}");
            
            // Buscar todas las clases que son endpoints
            var endpointTypes = allTypes
                .Where(type => EsUnEndpoint(type))
                .ToList();

            Console.WriteLine($"[SEEDER] Encontrados {endpointTypes.Count} endpoints");
            
            // Debug: Mostrar algunos tipos que estamos analizando
            var sampleEndpoints = allTypes
                .Where(t => t.Name.Contains("Endpoint"))
                .Take(5)
                .ToList();
                
            Console.WriteLine("[SEEDER] Muestra de tipos que contienen 'Endpoint':");
            foreach (var type in sampleEndpoints)
            {
                Console.WriteLine($"  - {type.Name} (es endpoint: {EsUnEndpoint(type)})");
                if (type.BaseType != null)
                {
                    Console.WriteLine($"    Base: {type.BaseType.Name}");
                }
            }

            // Para cada endpoint, buscar sus atributos de permisos
            foreach (var endpointType in endpointTypes)
            {
                Console.WriteLine($"[SEEDER] Analizando endpoint: {endpointType.Name}");
                
                var permissionAttributes = endpointType.GetCustomAttributes<RequirePermissionAttribute>();
                
                foreach (var attr in permissionAttributes)
                {
                    permissions.Add(new PermissionDefinition
                    {
                        Name = attr.PermissionName,
                        Resource = attr.Resource,
                        Type = attr.Type,
                        Description = attr.Description ?? $"Permiso para {attr.PermissionName}"
                    });
                    
                    Console.WriteLine($"[SEEDER] Permiso descubierto: {attr.PermissionName} ({attr.Resource}.{attr.Type})");
                }
                
                if (!permissionAttributes.Any())
                {
                    Console.WriteLine($"[SEEDER] Endpoint {endpointType.Name} no tiene atributos RequirePermission");
                }
            }
            
            // Eliminar duplicados por nombre
            var uniquePermissions = permissions.DistinctBy(p => p.Name).ToList();
            Console.WriteLine($"[SEEDER] Total de permisos únicos descubiertos: {uniquePermissions.Count}");
            
            return uniquePermissions;
        }

        /// <summary>
        /// Determina si una clase es un endpoint de FastEndpoints
        /// </summary>
        private static bool EsUnEndpoint(Type clase)
        {
            if (clase == null || clase.IsAbstract || clase.IsInterface)
                return false;

            // Verificar la jerarquía de herencia completa
            var baseType = clase.BaseType;
            while (baseType != null)
            {
                if (baseType.IsGenericType)
                {
                    var genericTypeDef = baseType.GetGenericTypeDefinition();
                    
                    // Verificar si hereda de Endpoint<,> usando comparación de tipo
                    if (genericTypeDef == typeof(Endpoint<,>))
                    {
                        return true;
                    }
                    
                    // Verificar si hereda de EndpointWithoutRequest<>
                    if (genericTypeDef == typeof(EndpointWithoutRequest<>))
                    {
                        return true;
                    }
                    
                    // Fallback: verificar por nombre si la comparación directa falla
                    if (genericTypeDef.Name.StartsWith("Endpoint") && 
                        genericTypeDef.Namespace == "FastEndpoints")
                    {
                        return true;
                    }
                }
                baseType = baseType.BaseType;
            }

            return false;
        }

        /// <summary>
        /// Crea o actualiza permisos en la base de datos (Upsert)
        /// </summary>
        private static async Task UpsertPermissions(SuntravelDbContext context, List<PermissionDefinition> permissions)
        {
            Console.WriteLine($"[SEEDER] Iniciando upsert de {permissions.Count} permisos...");
            
            foreach (var permissionDef in permissions)
            {
                // Buscar si el permiso ya existe
                var existingPermission = await context.Persmisions
                    .FirstOrDefaultAsync(p => p.Name == permissionDef.Name);
                    
                if (existingPermission == null)
                {
                    // No existe - Crear nuevo
                    var newPermission = new Permission
                    {
                        Name = permissionDef.Name,
                        Resource = permissionDef.Resource,
                        Type = permissionDef.Type,
                        Description = permissionDef.Description
                    };
                    
                    context.Persmisions.Add(newPermission);
                    Console.WriteLine($"[SEEDER] Creando permiso: {permissionDef.Name}");
                }
                else
                {
                    // Existe - Actualizar solo si cambió
                    bool hasChanges = false;
                    
                    if (existingPermission.Description != permissionDef.Description)
                    {
                        existingPermission.Description = permissionDef.Description;
                        hasChanges = true;
                    }
                    
                    if (existingPermission.Resource != permissionDef.Resource)
                    {
                        existingPermission.Resource = permissionDef.Resource;
                        hasChanges = true;
                    }
                    
                    if (existingPermission.Type != permissionDef.Type)
                    {
                        existingPermission.Type = permissionDef.Type;
                        hasChanges = true;
                    }
                    
                    if (hasChanges)
                    {
                        Console.WriteLine($"[SEEDER] Actualizando permiso: {permissionDef.Name}");
                    }
                }
            }
            
            await context.SaveChangesAsync();
            Console.WriteLine("[SEEDER] Permisos sincronizados exitosamente");
        }

        /// <summary>
        /// Crea el usuario SuperAdmin con todos los permisos del sistema
        /// También usa Upsert - crea si no existe, actualiza si existe
        /// </summary>
        private static async Task CreateSuperAdminWithAllPermissions(SuntravelDbContext context, AuthService authService)
        {
            Console.WriteLine("[SEEDER] Verificando usuario SuperAdmin...");
            
            // 1. Verificar/crear rol SuperAdmin
            var superAdminRole = await context.Roles
                .FirstOrDefaultAsync(r => r.Name == "SuperAdmin");
                
            if (superAdminRole == null)
            {
                superAdminRole = new Role
                {
                    Name = "SuperAdmin",
                    Description = "Administrador con acceso total al sistema",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                
                context.Roles.Add(superAdminRole);
                await context.SaveChangesAsync();
                Console.WriteLine("[SEEDER] Rol SuperAdmin creado");
            }
            
            // 2. Asignar TODOS los permisos al rol SuperAdmin
            await AssignAllPermissionsToRole(context, superAdminRole.Id);
            
            // 3. Verificar/crear usuario SuperAdmin
            var superAdminUser = await context.Users
                .FirstOrDefaultAsync(u => u.Email == "superadmin@suntravel.com");
                
            if (superAdminUser == null)
            {
                superAdminUser = new User
                {
                    Email = "superadmin@suntravel.com",
                    PasswordHash = authService.HashPassword("superadmin"), // ← Usando tu AuthService
                    FirstName = "Super",
                    LastName = "Admin",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailVerified = true
                };
                
                context.Users.Add(superAdminUser);
                await context.SaveChangesAsync();
                Console.WriteLine("[SEEDER] Usuario SuperAdmin creado");
            }
            else
            {
                // Actualizar password si cambió (opcional)
                var newPasswordHash = authService.HashPassword("superadmin");
                if (superAdminUser.PasswordHash != newPasswordHash)
                {
                    superAdminUser.PasswordHash = newPasswordHash;
                    Console.WriteLine("[SEEDER] Password de SuperAdmin actualizado");
                }
            }
            
            // 4. Asignar rol al usuario si no lo tiene
            var hasRole = await context.UserRoles
                .AnyAsync(ur => ur.UserId == superAdminUser.Id && ur.RoleId == superAdminRole.Id);
                
            if (!hasRole)
            {
                context.UserRoles.Add(new UserRole
                {
                    UserId = superAdminUser.Id,
                    RoleId = superAdminRole.Id,
                    AssignedAt = DateTime.UtcNow
                });
                
                await context.SaveChangesAsync();
                Console.WriteLine("[SEEDER] Rol SuperAdmin asignado al usuario");
            }
        }

        /// <summary>
        /// Asigna todos los permisos existentes en la base de datos al rol especificado
        /// </summary>
        private static async Task AssignAllPermissionsToRole(SuntravelDbContext context, int roleId)
        {
            // Obtener todos los permisos de la base de datos
            var allPermissions = await context.Persmisions.ToListAsync();
            
            // Obtener permisos ya asignados al rol
            var existingRolePermissions = await context.RolePermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId)
                .ToListAsync();
            
            // Encontrar permisos que faltan asignar
            var missingPermissions = allPermissions
                .Where(p => !existingRolePermissions.Contains(p.Id))
                .ToList();
            
            if (missingPermissions.Any())
            {
                // Crear las relaciones faltantes
                var newRolePermissions = missingPermissions.Select(p => new RolePermission
                {
                    RoleId = roleId,
                    PermissionId = p.Id,
                    AssignedAt = DateTime.UtcNow
                });
                
                context.RolePermissions.AddRange(newRolePermissions);
                await context.SaveChangesAsync();
                
                Console.WriteLine($"[SEEDER] Asignados {missingPermissions.Count} permisos nuevos al rol SuperAdmin");
            }
            else
            {
                Console.WriteLine("[SEEDER] El rol SuperAdmin ya tiene todos los permisos");
            }
        }
    }

    /// <summary>
    /// Clase auxiliar para representar un permiso descubierto desde los endpoints
    /// </summary>
    public class PermissionDefinition
    {
        public string Name { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public PermissionType Type { get; set; }
        public string? Description { get; set; }
    }
}
