using Microsoft.Extensions.Configuration;
using Producer.Models;
using Producer.Services;

namespace Producer;

class Program
{
    public async static Task Main()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        ConStrings conStrings = new ConStrings
        {
            BootstrapServers = config["Kafka:BootstrapServers"]!,
            UAVTopic = config["Kafka:Topics:UAVTopic"]!,
            PerimeterSensorTopic = config["Kafka:Topics:PerimeterSensorTopic"]!,
            FilePath = @"Data\field_reports.json"
        };
        LoadDataService loadDataService = new LoadDataService();
        IronGridProducer ironGridProducer = new IronGridProducer(conStrings);
        Orchestrator orchestrator = new Orchestrator(conStrings, loadDataService, ironGridProducer);

        await orchestrator.Play();
    }
}