using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using Api_de_Trufas.Context;
using Api_de_Trufas.Models;
using Api_de_Trufas.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

const string CorsPolicyName = "FrontendPwa";

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    });

builder.Services.AddEndpointsApiExplorer();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? new[]
    {
        "http://localhost:5173",
        "https://localhost:5173",
        "http://127.0.0.1:5173",
        "https://127.0.0.1:5173",
        "http://localhost:5500",
        "https://localhost:5500",
        "http://127.0.0.1:5500",
        "https://127.0.0.1:5500",
        "http://localhost:3000",
        "https://localhost:3000",
        "http://127.0.0.1:3000",
        "https://127.0.0.1:3000"
    };

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        CorsPolicyName,
        policy =>
        {
            policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    );
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "API de Trufas",
            Version = "v1",
            Description =
                "API para gerenciamento de trufas, estoque, pedidos e pagamentos."
        }
    );

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Cole somente o token JWT."
        }
    );

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        }
    );
});

var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection"
    ) ?? throw new InvalidOperationException(
        "A conexão com o banco não foi configurada."
    );

builder.Services.AddDbContext<TrufaContext>(
    options =>
        options.UseSqlServer(connectionString)
);

builder.Services
    .AddIdentityCore<Usuario>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<TrufaContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

var jwtKey =
    builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "A chave JWT não foi configurada."
    );

var jwtIssuer =
    builder.Configuration["Jwt:Issuer"]
    ?? "ApiDeTrufas";

var jwtAudience =
    builder.Configuration["Jwt:Audience"]
    ?? "ApiDeTrufasFrontend";

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)
                    ),

                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role,

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<TokenService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "API de Trufas v1"
        );
    });
}

app.UseHttpsRedirection();

app.UseCors(CorsPolicyName);

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

 using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var logger = services
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("InicializacaoBanco");

    try
    {
        var context =
            services.GetRequiredService<TrufaContext>();

        await context.Database.MigrateAsync();

        var roleManager =
            services.GetRequiredService<
                RoleManager<IdentityRole>
            >();

        var userManager =
            services.GetRequiredService<
                UserManager<Usuario>
            >();

        var configuration =
            services.GetRequiredService<IConfiguration>();

        await DbInitializer.InicializarAsync(
            roleManager,
            userManager,
            configuration
        );

        logger.LogInformation(
            "Banco, migrations e dados iniciais carregados com sucesso."
        );
    }
    catch (Exception exception)
    {
        logger.LogCritical(
            exception,
            "Não foi possível inicializar o banco de dados."
        );

        throw;
    }
}

app.Run();
