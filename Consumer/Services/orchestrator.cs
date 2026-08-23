using Confluent.Kafka;
using Consumer.Models;
using Consumer.Models.Readings;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Consumer.Services
{
    public class Orchestrator
    {
        public IServiceProvider Provider { get; set; }
        public Orchestrator(IServiceProvider provider)
        {
            Provider = provider;
        }
        public async Task Play()
        {
            using var scop = Provider.CreateScope();
            ConStrings ConStrings = Provider.GetRequiredService<ConStrings>();
            LoadToDbService loadToDbService = Provider.GetRequiredService<LoadToDbService>();
            IronGridConsumer consumer = Provider.GetRequiredService<IronGridConsumer>();
            while (true)
            {
                var consumResult = await consumer.Consume();
                if (consumResult == null)
                {
                    continue;
                }
                try
                {
                    var result = JsonSerializer.Deserialize<AssetReding>(consumResult.Message.Value);
                    if (result == null)
                    {
                        Console.WriteLine("Invalid message");

                    }
                    else if (consumResult.Topic == ConStrings.UAVTopic)
                    {
                        bool success = await loadToDbService.AddUAVToDb(result);
                        if (success == true)
                        {
                            Console.WriteLine("Uav send");
                        }
                    }
                    else if (consumResult.Topic == ConStrings.PerimeterSensorTopic)
                    {
                        bool success = await loadToDbService.AddPerimeterSensorToDb(result);
                        if (success == true)
                        {
                            Console.WriteLine("PerimeterSensor send");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"faile to send asset status. reason: {ex.Message}");
                }
            }
            consumer.Dispose();
        }
    }
}
