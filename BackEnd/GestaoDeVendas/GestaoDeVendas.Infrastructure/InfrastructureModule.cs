using GestaoDeVendas.Domain.IRepositories;
using GestaoDeVendas.Domain.Services;
using GestaoDeVendas.Infrastructure.Auth;
using GestaoDeVendas.Infrastructure.Persistance;
using GestaoDeVendas.Infrastructure.Persistance.Context;
using GestaoDeVendas.Infrastructure.Persistance.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace GestaoDeVendas.Infrastructure
{
    public static class InfrastructureModule
    {
        // O HMAC-SHA256 exige uma chave de pelo menos 256 bits.
        private const int TamanhoMinimoJwtKeyEmBytes = 32;

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services
               .AddPersistence(configuration)
               .AddRepositories()
               .AddAuthentication(configuration);

            return services;
        }

        private static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString).ConfigureWarnings(w => w.Ignore(RelationalEventId.CommandExecuted)));

            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IProdutoRepository, ProdutoRepository>();
            services.AddScoped<IVendaRepository, VendaRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        private static IServiceCollection AddAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtKey = ObterJwtKey(configuration);

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.Zero,

                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(jwtKey)
                    };
                });

            services.AddScoped<IAuthService, AuthService>();

            return services;
        }

        private static byte[] ObterJwtKey(IConfiguration configuration)
        {
            var jwtKey = Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? string.Empty);

            if (jwtKey.Length < TamanhoMinimoJwtKeyEmBytes)
                throw new InvalidOperationException(
                    $"Configure Jwt:Key com pelo menos {TamanhoMinimoJwtKeyEmBytes} caracteres. Com Docker, use JWT_KEY no arquivo .env; sem Docker, use dotnet user-secrets.");

            return jwtKey;
        }
    }
}