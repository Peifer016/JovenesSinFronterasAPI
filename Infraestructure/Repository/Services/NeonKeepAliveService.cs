using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Infrastructure.Repository
{
    public class NeonKeepAliveService : BackgroundService
    {
        private readonly string _connectionString;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);
        private readonly ILogger<NeonKeepAliveService> _logger;

        public NeonKeepAliveService(IConfiguration configuration, ILogger<NeonKeepAliveService> logger)
        {
            // ✅ Cambiar a "DefaultConnection" que es el nombre en tu appsettings.json
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            _logger = logger;

            // Verificar si se encontró el connection string
            if (string.IsNullOrEmpty(_connectionString))
            {
                _logger.LogError("❌ ConnectionString 'DefaultConnection' NO encontrado");
                throw new ArgumentException("ConnectionString 'DefaultConnection' no configurado");
            }
            else
            {
                _logger.LogInformation("✅ ConnectionString encontrado, iniciando servicio...");
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var connection = new NpgsqlConnection(_connectionString);
                    await connection.OpenAsync(stoppingToken);

                    using var command = new NpgsqlCommand("SELECT 1", connection);
                    var result = await command.ExecuteScalarAsync(stoppingToken);

                    _logger.LogInformation("✅ Conexión Neon activa: {Time}", DateTime.Now);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error manteniendo conexión Neon");
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }
    }
}