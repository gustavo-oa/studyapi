using System;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace StudyApi.Infrastructure.Data
{
    public class DatabaseInitializer : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DatabaseInitializer> _logger;

        public DatabaseInitializer(IServiceScopeFactory scopeFactory, ILogger<DatabaseInitializer> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var factory = scope.ServiceProvider.GetRequiredService<IDbConnectionFactory>();

            const string sql = @"
                CREATE TABLE IF NOT EXISTS products (
                    id uuid PRIMARY KEY,
                    nome text NOT NULL,
                    price numeric(18,2) NOT NULL,
                    createdate timestamp with time zone NOT NULL DEFAULT current_timestamp,
                    updatedate timestamp with time zone NOT NULL DEFAULT current_timestamp,
                    isenabled boolean NOT NULL DEFAULT true
                );";

            try
            {
                using var conn = factory.CreateConnection();

                if (conn is Npgsql.NpgsqlConnection npgConn)
                {
                    await npgConn.OpenAsync(cancellationToken);
                    await npgConn.ExecuteAsync(sql, commandTimeout: 0);
                }
                else
                {
                    conn.Open();
                    await conn.ExecuteAsync(sql, commandTimeout: 0);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing database tables");
                throw;
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
