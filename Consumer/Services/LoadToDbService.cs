using Consumer.Data;
using Consumer.Models;
using Consumer.Models.Readings;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer.Services
{
    public class LoadToDbService
    {
        public AppDbContext DbContext { get; set; }
        public LoadToDbService(AppDbContext dbContext)
        {
            DbContext = dbContext;
        }
        public async Task<Asset?> GetAssetByIdAsync(int id)
        {
            Asset? exist = await DbContext.Assets
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();
            return exist;

        }
        public async Task<AssetLiveStatus?> GetAssetLiveStatusById(int id)
        {
            AssetLiveStatus? assetLiveStatus = await DbContext.AssetLiveStatuses
                .Where(a => a.AssetId == id)
                .FirstOrDefaultAsync();
            return assetLiveStatus;
        }
        public bool ValidateUAV(AssetReding assetReding, out string processedStatus)
        {
            int rawValueInt;
            processedStatus = "Warning";
            bool isVerified = false;
            if (int.TryParse(assetReding.rawValue, out rawValueInt))
            {
                if (rawValueInt > 0 && rawValueInt <= 19)
                {
                    isVerified = true;
                    processedStatus = "Warning";
                }
                if (rawValueInt >= 20 && rawValueInt <= 100)
                {
                    isVerified = true;
                    processedStatus = "Stable";
                }
            }
            return isVerified;
        }
        public bool ValidatePerimeterSensor(AssetReding assetReding, out string processedStatus)
        {
            processedStatus = "Warning";
            bool isVerified = false;
            foreach (string val in Consts.goodPermiterRawValues)
            {
                if (assetReding.rawValue == val)
                {
                    isVerified = true;
                    processedStatus = "Stable";
                }
            }
            foreach (string val in Consts.BadPermiterRawValues)
            {
                if (assetReding.rawValue == val)
                {
                    isVerified = true;
                    processedStatus = "Warning";
                }
            }
            return isVerified;
        }
        public async Task<bool> AddUAVToDb(AssetReding assetReding)
        {
            var assetExist = await GetAssetByIdAsync(assetReding.assetId);
            if (assetExist == null)
            {
                Console.WriteLine("Asset id not found");
                return false;
            }
            string processedStatus = "Warning";
            bool isVerified = ValidateUAV(assetReding, out processedStatus);
            AssetLiveStatus? statusExist = await GetAssetLiveStatusById(assetReding.assetId);
            if (statusExist == null)
            {
                DbContext.AssetLiveStatuses.Add(new AssetLiveStatus
                {
                    ProcessedStatus = processedStatus,
                    IsVerified = isVerified,
                    AssetId = assetReding.assetId,
                    AssetType = assetReding.AssetType,
                    LastUpdate = DateTime.Now,
                    RawValue = assetReding.rawValue,
                    Asset = assetExist
                });
                await DbContext.SaveChangesAsync();
                return true;
            }

            statusExist.ProcessedStatus = processedStatus;
            statusExist.IsVerified = isVerified;
            statusExist.AssetId = assetReding.assetId;
            statusExist.AssetType = assetReding.AssetType;
            statusExist.LastUpdate = DateTime.Now;
            statusExist.RawValue = assetReding.rawValue;
            statusExist.Asset = assetExist;
            await DbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> AddPerimeterSensorToDb(AssetReding assetReding)
        {
            var assetExist = await GetAssetByIdAsync(assetReding.assetId);
            if (assetExist == null)
            {
                Console.WriteLine("Asset id not found");
                return false;
            }
            string processedStatus = "Warning";
            bool isVerified = ValidatePerimeterSensor(assetReding, out processedStatus);
            AssetLiveStatus? statusExist = await GetAssetLiveStatusById(assetReding.assetId);
            if (statusExist == null)
            {
                DbContext.AssetLiveStatuses.Add(new AssetLiveStatus
                {
                    ProcessedStatus = processedStatus,
                    IsVerified = isVerified,
                    AssetId = assetReding.assetId,
                    AssetType = assetReding.AssetType,
                    LastUpdate = DateTime.Now,
                    RawValue = assetReding.rawValue,
                    Asset = assetExist
                });
                await DbContext.SaveChangesAsync();
                return true;
            }

            statusExist.ProcessedStatus = processedStatus;
            statusExist.IsVerified = isVerified;
            statusExist.AssetId = assetReding.assetId;
            statusExist.AssetType = assetReding.AssetType;
            statusExist.LastUpdate = DateTime.Now;
            statusExist.RawValue = assetReding.rawValue;
            statusExist.Asset = assetExist;
            await DbContext.SaveChangesAsync();
            return true;
        }
    }
}
