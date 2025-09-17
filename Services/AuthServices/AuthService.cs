using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Suntravel.Data;
using Suntravel.Data.Models.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Suntravel.Services.AuthServices.AuthRequest;
using Suntravel.Services.AuthServices.AuthResults;

namespace Suntravel.Services.AuthServices
{
    public class AuthService
    {
        private readonly SuntravelDbContext _dbContext;
        private readonly IConfiguration _configuration;
        private readonly string _jwtKey;
        private readonly string _jwtIssuer;
        private readonly string _jwtAudience;

        public AuthService(SuntravelDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
            _jwtKey = _configuration["Auth:SecretKey"] ?? "tu-clave-secreta-muy-larga-para-suntravel-api-2025";
            _jwtIssuer = _configuration["Auth:Issuer"] ?? "SuntravelAPI";
            _jwtAudience = _configuration["Auth:Audience"] ?? "SuntravelUsers";
        }

        // 🔐 MÉTODO 1: Registrar usuario de tipo cliente
        public async Task<Suntravel.Services.AuthServices.AuthResults.AuthResult> RegisterUserAsync(RegisterRequest request)
        {
            try
            {
                // Validar si el usuario ya existe
                var existingUser = await _dbContext.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

                if (existingUser != null)
                {
                    return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                    {
                        Success = false,
                        Message = "El usuario ya existe con este email"
                    };
                }

                // Crear usuario
                var user = new User
                {
                    Email = request.Email.ToLower().Trim(),
                    PasswordHash = HashPassword(request.Password),
                    FirstName = request.FirstName.Trim(),
                    LastName = request.LastName.Trim(),
                    PhoneNumber = request.PhoneNumber?.Trim(),
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailVerified = false // Por defecto no verificado
                };

                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync();

                // Asignar rol por defecto (Client)
                var clientRole = await _dbContext.Roles
                    .FirstOrDefaultAsync(r => r.Name == "Client");

                if (clientRole != null)
                {
                    _dbContext.UserRoles.Add(new UserRole
                    {
                        UserId = user.Id,
                        RoleId = clientRole.Id,
                        AssignedAt = DateTime.UtcNow
                    });
                    await _dbContext.SaveChangesAsync();
                }

                 // Generar JWT Token
                var token = GenerateJwtToken(user);

                return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                {
                    Success = true,
                    Message = "Usuario registrado exitosamente",
                    Token = token,
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FullName = user.FullName,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        PhoneNumber = user.PhoneNumber,
                        CreatedAt = user.CreatedAt,
                        LastLoginAt = user.LastLoginAt,
                        IsActive = user.IsActive,
                        EmailVerified = user.EmailVerified,
                        Roles = new List<string>{ "Client" }
                    }
                };
            }
            catch (Exception ex)
            {
                return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                {
                    Success = false,
                    Message = $"Error interno: {ex.Message}"
                };
            }
        }

        // 🔑 MÉTODO 2: Login de usuario
        public async Task<Suntravel.Services.AuthServices.AuthResults.AuthResult> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _dbContext.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                            .ThenInclude(r => r.RolePermissions)
                                .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

                if (user == null || !user.IsActive || !VerifyPassword(request.Password, user.PasswordHash))
                {
                    return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                    {
                        Success = false,
                        Message = "Email o contraseña incorrectos"
                    };
                }

                // Actualizar último login
                user.LastLoginAt = DateTime.UtcNow;
                await _dbContext.SaveChangesAsync();

                // Generar JWT Token
                var token = GenerateJwtToken(user);

                return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                {
                    Success = true,
                    Message = "Login exitoso",
                    Token = token,
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FullName = user.FullName,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        PhoneNumber = user.PhoneNumber,
                        CreatedAt = user.CreatedAt,
                        LastLoginAt = user.LastLoginAt,
                        IsActive = user.IsActive,
                        EmailVerified = user.EmailVerified,
                        Roles = user.UserRoles?.Select(ur => ur.Role.Name).ToList() ?? new List<string>()
                    },
                    ExpiresAt = DateTime.UtcNow.AddHours(8) // Token expira en 8 horas
                };
            }
            catch (Exception ex)
            {
                return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                {
                    Success = false,
                    Message = $"Error interno: {ex.Message}"
                };
            }
        }


         // 🔐 MÉTODO 1: Crear usuario de tipo cliente
        public async Task<Suntravel.Services.AuthServices.AuthResults.AuthResult> CreateUserAsync(RegisterRequest request)
        {
            try
            {
                // Validar si el usuario ya existe
                var existingUser = await _dbContext.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

                if (existingUser != null)
                {
                    return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                    {
                        Success = false,
                        Message = "El usuario ya existe con este email"
                    };
                }

                // Crear usuario
                var user = new User
                {
                    Email = request.Email.ToLower().Trim(),
                    PasswordHash = HashPassword(request.Password),
                    FirstName = request.FirstName.Trim(),
                    LastName = request.LastName.Trim(),
                    PhoneNumber = request.PhoneNumber?.Trim(),
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailVerified = false // Por defecto no verificado
                };

                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync();

                // Asignar rol por defecto (Client)
                var role = await _dbContext.Roles
                    .FirstOrDefaultAsync(r => r.Name == request.Rol);

                if (role != null)
                {
                    _dbContext.UserRoles.Add(new UserRole
                    {
                        UserId = user.Id,
                        RoleId = role.Id,
                        AssignedAt = DateTime.UtcNow
                    });
                    await _dbContext.SaveChangesAsync();
                }

                return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                {
                    Success = true,
                    Message = "Usuario registrado exitosamente",
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FullName = user.FullName,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        PhoneNumber = user.PhoneNumber,
                        CreatedAt = user.CreatedAt,
                        LastLoginAt = user.LastLoginAt,
                        IsActive = user.IsActive,
                        EmailVerified = user.EmailVerified,
                        Roles = user.UserRoles?.Select(ur => ur.Role.Name).ToList() ?? new List<string>()
                    }
                };
            }
            catch (Exception ex)
            {
                return new Suntravel.Services.AuthServices.AuthResults.AuthResult
                {
                    Success = false,
                    Message = $"Error interno: {ex.Message}"
                };
            }
        }


        //Private Methods
        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtKey);

            // Claims del usuario
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Name, user.FullName),
                new("UserId", user.Id.ToString()),
                new("Email", user.Email),
                new("FullName", user.FullName)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                Issuer = _jwtIssuer,
                Audience = _jwtAudience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public string HashPassword(string password)
        {
            // Usando PBKDF2 que es más seguro que SHA256
            using var rng = RandomNumberGenerator.Create(); 
            var salt = new byte[32];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);

            var hashBytes = new byte[64];
            Array.Copy(salt, 0, hashBytes, 0, 32);
            Array.Copy(hash, 0, hashBytes, 32, 32);

            return Convert.ToBase64String(hashBytes);
        }
        
        private bool VerifyPassword(string password, string hashedPassword)
        {
            var hashBytes = Convert.FromBase64String(hashedPassword);
            var salt = new byte[32];
            Array.Copy(hashBytes, 0, salt, 0, 32);
            
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);
            
            for (int i = 0; i < 32; i++)
            {
                if (hashBytes[i + 32] != hash[i])
                    return false;
            }
            return true;
        }
    }
}