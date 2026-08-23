using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Producer.Models;

namespace Producer.Services
{
    public class Orchestrator
    {
        public ConStrings ConStrings{ get; set; }
        public LoadDataService LoadDataService { get; set; }
        public IronGridProducer IronGridProducer { get; set; }
        public Orchestrator(ConStrings conStrings,
            LoadDataService loadDataService,
            IronGridProducer ironGridProducer)
        {
            ConStrings = conStrings;
            LoadDataService = loadDataService;
            IronGridProducer = ironGridProducer;
        }
        public async Task Play()
        {
            var assets = LoadDataService.ReadAssetFromFile(ConStrings.FilePath);
            if (assets == null)
            {
                Console.WriteLine("full file not found");
                return;
            }
            foreach (AssetReding asset in assets)
            {
                if (asset.AssetType == "UAV")
                {
                    await IronGridProducer.SendUav(asset);
                    Console.WriteLine("UAV send");
                }
                else if (asset.AssetType == "PerimeterSensor")
                {
                    await IronGridProducer.SendPerimeterSensor(asset);
                    Console.WriteLine("PerimeterSensor send");
                }
                else
                {
                    Console.WriteLine("not valid type");
                }
            }
            IronGridProducer.Dispose();
        }
    }
}
