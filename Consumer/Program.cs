using Consumer.Data;
using Consumer.Models;
using Consumer.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Consumer;
class Program
{
    public async static Task Main()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        var serviceCollection = new ServiceCollection();
        
        serviceCollection.AddSingleton(sp => new ConStrings
        {
            BootstrapServers = config["Kafka:BootstrapServers"]!,
            UAVTopic = config["Kafka:Topics:UAVTopic"]!,
            PerimeterSensorTopic = config["Kafka:Topics:PerimeterSensorTopic"]!,
            GroupId = config["Kafka:GroupId"]!,
            MySqlConneectionString = config["ConnectionStrings:MySql"]!
        });
        
        string sqlConnectionString = config["ConnectionStrings:MySql"]!;
        serviceCollection.AddDbContext<AppDbContext>(options =>
        options.UseMySql(sqlConnectionString, ServerVersion.AutoDetect(sqlConnectionString)));

        serviceCollection.AddScoped<LoadToDbService>();
        serviceCollection.AddSingleton<IronGridConsumer>();
        serviceCollection.AddScoped<Orchestrator>();

        var provider = serviceCollection.BuildServiceProvider();
        try
        {
            await provider.GetRequiredService<Orchestrator>().Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Somthing get wrong. reason:{ex.Message}");
        }
    }
}