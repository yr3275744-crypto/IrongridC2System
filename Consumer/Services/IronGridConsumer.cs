using Confluent.Kafka;
using Consumer.Models;
using Consumer.Models.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Consumer.Services
{
    public class IronGridConsumer
    {
        public ConStrings ConStrings { get; set; }
        private readonly IConsumer<Ignore, string> _consumer;
        public IronGridConsumer(ConStrings conStrings)
        {
            ConStrings = conStrings;
            var config = new ConsumerConfig
            {
                BootstrapServers = ConStrings.BootstrapServers,
                GroupId = ConStrings.GroupId,
                AutoOffsetReset = AutoOffsetReset.Earliest
            };
            _consumer = new ConsumerBuilder<Ignore, string>(config).Build();
            _consumer.Subscribe([ConStrings.UAVTopic, ConStrings.PerimeterSensorTopic]);
        }
        public async Task<ConsumeResult<Ignore, string>?> Consume()
        {
            var consumResult = _consumer.Consume(TimeSpan.FromSeconds(2));
            if (consumResult == null || consumResult.Message!.Value == null)
            {
                return null;
            }
            return consumResult;
        }
        public void Dispose()
        {
            _consumer.Dispose();
        }
    }
}
