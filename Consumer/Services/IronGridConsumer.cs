using Confluent.Kafka;
using Consumer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

    }
}
