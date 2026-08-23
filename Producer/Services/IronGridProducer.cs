using Confluent.Kafka;
using Producer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Producer.Services
{
    public class IronGridProducer
    {
        public ConStrings ConStrings { get; set; }
        private readonly IProducer<Null, string> _producer;
        public IronGridProducer(ConStrings conStrings)
        {
            ConStrings = conStrings;
            var config = new ProducerConfig
            {
                BootstrapServers = ConStrings.BootstrapServers
            };
            _producer = new ProducerBuilder<Null, string>(config).Build();
        }
        public async Task<bool> SendUav(AssetReding asset)
        {
            string value = JsonSerializer.Serialize(asset);
            var message = new Message<Null, string>
            {
                Value = value
            };
            var result = await _producer.ProduceAsync(ConStrings.UAVTopic, message);
            return true;
        }
        public async Task<bool> SendPerimeterSensor(AssetReding asset)
        {
            string value = JsonSerializer.Serialize(asset);
            var message = new Message<Null, string>
            {
                Value = value
            };
            var result = await _producer.ProduceAsync(ConStrings.PerimeterSensorTopic, message);
            return true;
        }
        public void Dispose()
        {
            _producer.Flush();
            _producer.Dispose();
        }
    }
}
