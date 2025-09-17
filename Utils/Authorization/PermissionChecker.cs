// Utils/Authorization/PermissionChecker.cs
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using System.Security.Claims;

namespace Suntravel.Utils.Authorization
{
    public class PermissionChecker
    {
        private readonly SuntravelDbContext _context;

        public PermissionChecker(SuntravelDbContext dbContext)
        {
            _context = dbContext;
        }

    
        public async Task<bool> UserHasPermission(int userId, string permissionName)
        {
            return await _context.Users
                .Where(u => u.Id == userId)
                .SelectMany(u => u.UserRoles)
                .Where(ur => ur.Role.IsActive) // Solo roles activos
                .SelectMany(ur => ur.Role.RolePermissions)
                .AnyAsync(rp => rp.Permission.Name == permissionName);
        }

        public int? GetUserIdFromContext(HttpContext httpContext)
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId) ? userId : null;
        }

        public async Task<List<string>> GetUserPermissions(int userId)
        {
            return await _context.Users
                .Where(u => u.Id == userId)
                .SelectMany(u => u.UserRoles)
                .Where(ur => ur.Role.IsActive)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Name)
                .Distinct()
                .ToListAsync();
        }
    }
}
