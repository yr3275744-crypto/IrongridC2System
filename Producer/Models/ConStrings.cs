using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Producer.Models
{
    public class ConStrings
    {
        public string BootstrapServers { get; set; } = string.Empty;
        public string UAVTopic { get; set; } = string.Empty;
        public string PerimeterSensorTopic { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
    }
}
