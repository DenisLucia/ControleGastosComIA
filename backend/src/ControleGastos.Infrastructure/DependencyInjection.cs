using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ControleGastos.Infrastructure.Data;
using ControleGastos.Domain.Interfaces;
using ControleGastos.Application.Interfaces;
using ControleGastos.Application.Services;
using ControleGastos.Infrastructure.Extensions;
using Serilog.Events;

namespace ControleGastos.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // Configuração do logging
            var loggingLevel = LogEventLevel.Information;
            if (configuration["Serilog:MinimumLevel:Default"] is string logLevel)
            {
                if (Enum.TryParse<LogEventLevel>(logLevel, out var parsedLevel))
                {
                    loggingLevel = parsedLevel;
                }
            }
            services.AddLogging(loggingLevel);

            // Configurar logging específico para algumas áreas da aplicação
            services.AddLoggingForContext("ControleGastos.Infrastructure", LogEventLevel.Debug)
                   .AddLoggingForContext("ControleGastos.Application", LogEventLevel.Information);

            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<IExpenseService, ExpenseService>();

            // Categories
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICategoryService, CategoryService>();

            return services;
        }
    }
}