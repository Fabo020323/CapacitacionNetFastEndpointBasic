using FastEndpoints;
using FastEndpoints.Swagger;
using Utils.Options;
using Suntravel.Services.EmailServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Suntravel.Services.OpenPayService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FluentValidation;
using Minio;
using Suntravel.Abstractions;
using Suntravel.Behaviors;
using Suntravel.Services.MinioService;
using Suntravel.Utils.Options;
using Suntravel.Services.AuthServices;
using Suntravel.Data.Seeders;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Endpoint.DestinationEndpoints.DestinationResponse;
using Suntravel.Endpoint.DestinationEndpoints.DestinationsHandlers;
using Suntravel.Endpoint.PaymentEndpoints.Handlers;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;
using Suntravel.Services.PaymentService;
using Suntravel.Utils;
using SuntravelDbContext = Suntravel.Data.SuntravelDbContext;

var builder = WebApplication.CreateBuilder(args);

//Conection to db
builder.Services.AddDbContext<SuntravelDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("stringConnection")));
//Connect to minio
builder.Services.Configure<MinioOptions>(builder.Configuration.GetSection(MinioOptions.SectionName));
builder.Services.AddScoped<IBlobServices, MinioBlobServices>();
//Use Email Service
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("EmailOptions"));
builder.Services.AddScoped<IEmailService, EmailService>();

//Use Email Verification Service
builder.Services.AddScoped<Suntravel.Services.EmailVerificationService.IEmailVerificationService, Suntravel.Services.EmailVerificationService.EmailVerificationService>();


//Use Payment Service
builder.Services.AddScoped<IPaymentService, PaymentService>();

//Use Payment Service
builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddScoped<HashService>();

//Use OpenPay Service
builder.Services.Configure<OpenPayOptions>(builder.Configuration.GetSection("OpenPayOptions"));
builder.Services.AddScoped<OpenPayService>();
builder.Services.AddScoped<WebhookService>();

//Use Auth Service
builder.Services.AddScoped<AuthService>();

// User Profile Service
builder.Services.AddScoped<Suntravel.Services.UserProfile.UserProfileService>();

//Use Permission Checker for authorization
builder.Services.AddScoped<Suntravel.Utils.Authorization.PermissionChecker>();

builder.Services.AddScoped<IRequestHandler<GetPaymentDetailsRequest, GetPaymentDetailsResponse>, GetPaymentDetailsHandler>();
builder.Services.AddScoped<IRequestHandler<UpdateDestinationRequest, UpdateDestinationsResponse>, UpdateDestinationRequestHandler>();
builder.Services.AddScoped(typeof(RequestPipeline));

builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));

//Configure JWT
var jwtKey = builder.Configuration["Auth:SecretKey"];
var jwtIssuer = builder.Configuration["Auth:Issuer"];
var jwtAudience = builder.Configuration["Auth:Audience"];

if (string.IsNullOrEmpty(jwtKey))
    throw new InvalidOperationException("JWT SecretKey not configured");

//Add services to authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero // Elimina el tiempo de gracia de 5 minutos por defecto
    };
});

// Add services to the container.
builder.Services
    .AddAuthorization()
    .AddFastEndpoints()
    .AddSwaggerGen();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();


// Configuración de CORS mejorada
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
    
    // Política mejorada para desarrollo que permite credenciales
    options.AddPolicy("AllowDevelopment", policy =>
    {
        policy.WithOrigins(
                "http://localhost:8083",
                "https://localhost:8083",
                "http://localhost:3000",
                "https://localhost:3000",
                "http://127.0.0.1:3000",
                "http://127.0.0.1:8083"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .SetIsOriginAllowedToAllowWildcardSubdomains(); // Permite subdominios
    });
});

builder.Services.SwaggerDocument(o =>
{
    o.DocumentSettings = s =>
    {
        s.Title = "Suntravel";
        s.Version = "v1";
    };
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowDevelopment");
    app.UseDeveloperExceptionPage(); 
}
else
{
    app.UseCors("AllowAllOrigins");
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            
            // Asegúrate de que los encabezados CORS se incluyan en las respuestas de error
            if (context.Request.Headers.TryGetValue("Origin", out var origins))
            {
                context.Response.Headers.Append("Access-Control-Allow-Origin", origins.First());
                context.Response.Headers.Append("Access-Control-Allow-Credentials", "true");
                context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
                context.Response.Headers.Append("Access-Control-Allow-Headers", "Content-Type, Authorization");
            }
            
            await context.Response.WriteAsJsonAsync(new { error = "Se produjo un error interno en el servidor." });
        });
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseSwaggerGen();

app.UseFastEndpoints(c => {
    c.Endpoints.RoutePrefix = "suntravel";
    c.Serializer.Options.DefaultIgnoreCondition = 
        System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

// Inicialización de la base de datos y Minio
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SuntravelDbContext>();
    
    // dbContext.Database.EnsureDeleted();
    dbContext.Database.Migrate();

    // 🌱 SEEDING: Auto-crear permisos y usuario SuperAdmin
    var authService = scope.ServiceProvider.GetRequiredService<AuthService>();
    await DatabaseSeeder.SeedDatabase(dbContext, authService);

    var minioOptions = scope.ServiceProvider.GetRequiredService<IOptions<MinioOptions>>().Value;

    var minioClient = new MinioClient()
      .WithEndpoint(minioOptions.Endpoint, minioOptions.Port)
      .WithCredentials(minioOptions.AccessKey, minioOptions.SecretKey)
      .WithSSL(minioOptions.UseSsl) 
      .Build();
}

app.Run();