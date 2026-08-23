using Producer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Producer.Services
{
    public class LoadDataService
    {
        public List<AssetReding>? ReadAssetFromFile(string path)
        {
            string raw = File.ReadAllText(path);
            List<AssetReding>? assets = JsonSerializer.Deserialize<List<AssetReding>>(raw);
            return assets;
        }
    }
}
