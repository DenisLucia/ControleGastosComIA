using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;

namespace ControleGastos.Infrastructure.Extensions
{
    /// <summary>
    /// Fornece métodos de extensão para configurar o logging na aplicação.
    /// </summary>
    public static class LoggingExtensions
    {
        /// <summary>
        /// Configura o logging para a aplicação usando Serilog.
        /// </summary>
        /// <param name="services">A coleção de serviços da aplicação.</param>
        /// <param name="minimumLevel">O nível mínimo de log a ser capturado. Se não especificado, usa Information.</param>
        /// <returns>IServiceCollection para encadeamento de métodos.</returns>
        public static IServiceCollection AddLogging(this IServiceCollection services, LogEventLevel minimumLevel = LogEventLevel.Information)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Is(minimumLevel)
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .WriteTo.Console()
                .WriteTo.File("Logs/log-.txt", 
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            services.AddSerilog();
            return services;
        }

        /// <summary>
        /// Configura o logging específico para uma classe ou namespace.
        /// </summary>
        /// <param name="services">A coleção de serviços da aplicação.</param>
        /// <param name="sourceContext">O nome da classe ou namespace para configurar o logging.</param>
        /// <param name="minimumLevel">O nível mínimo de log para este contexto específico.</param>
        /// <returns>IServiceCollection para encadeamento de métodos.</returns>
        public static IServiceCollection AddLoggingForContext(this IServiceCollection services, string sourceContext, LogEventLevel minimumLevel)
        {
            var logger = Log.ForContext("SourceContext", sourceContext);
            logger.Write(minimumLevel, "Configurando logging para {SourceContext} com nível mínimo {MinimumLevel}", sourceContext, minimumLevel);

            return services;
        }

        /// <summary>
        /// Encerra o logger de forma apropriada ao finalizar a aplicação.
        /// </summary>
        public static void CloseAndFlush()
        {
            Log.CloseAndFlush();
        }
    }
}