using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyConApp;
using MyConApp.EN;
using MySqlConnector;
using System.Data;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration(appConfiguration =>
    {
        appConfiguration.SetBasePath(AppContext.BaseDirectory);
        appConfiguration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((_, services) =>
    {
        services.AddTransient<EmailService>();
    })
    .Build();

var configuration = host.Services.GetRequiredService<IConfiguration>();
var connectionString = configuration.GetConnectionString("DefaultConnection");
var emailService = host.Services.GetRequiredService<EmailService>();

try
{
    Subscription? lastSubscription = null;

    await using (var connection = new MySqlConnection(connectionString))
    {
        await connection.OpenAsync();

        await using var command = new MySqlCommand("getLastSubscription", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            lastSubscription = new Subscription
            {
                Id = reader.GetInt32("subscriptionId"),
                FirstName = reader.GetString("firstName"),
                LastName = reader.GetString("lastName"),
                Email = reader.GetString("email"),
                Amount = reader.GetDecimal("amount"),
                Status = reader.GetInt32("status"),
                IsPaid = reader.GetBoolean("isPaid"),
                CreatedAt = reader.IsDBNull(reader.GetOrdinal("createdAt"))
                    ? null
                    : reader.GetDateTime("createdAt")
            };
        }
    }

    if (lastSubscription is not null)
    {
        string customerName = $"{lastSubscription.FirstName} {lastSubscription.LastName}";
        string subject = "Ejecución exitosa del proceso";
        string body = $"El proceso finalizó correctamente a las {DateTime.Now:yyyy-MM-dd HH:mm:ss}. Monto registrado: <b>${lastSubscription.Amount:F2}</b>.";
        await emailService.SendEmailAsync(subject, body, customerName);
    }
    else
    {
        string subject = "Ejecución exitosa del proceso (sin registros)";
        string body = $"El proceso finalizó correctamente a las {DateTime.Now:yyyy-MM-dd HH:mm:ss}, pero no se encontraron registros en la base de datos.";
        await emailService.SendEmailAsync(subject, body, "Sin registros");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error durante la ejecución: {ex.Message}");
    string subject = "Error en la ejecución del proceso";
    string body = $"El proceso falló a las {DateTime.Now:yyyy-MM-dd HH:mm:ss}.<br><br>Mensaje de error: {ex.Message}";
    await emailService.SendEmailAsync(subject, body, "N/A");
}
