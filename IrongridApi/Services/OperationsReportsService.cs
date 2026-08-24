using IrongridApi.Data;
using IrongridApi.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace IrongridApi.Services
{
    public class OperationsReportsService
    {
        public AppDbContext DbContext { get; set; }
        public OperationsReportsService(AppDbContext dbContext)
        {
            DbContext = dbContext;
        }
        public async Task<IEnumerable<CriticalAssetDto>> CriticalAssets()
        {
            var result = await DbContext.AssetLiveStatus
                .Where(a => a.ProcessedStatus == "Warning" || a.IsVerified == false)
                .Select(a => new CriticalAssetDto
                {
                    AssetId = a.AssetId,
                    AssetSerial = a.Asset.AssetSerial,
                    AssetType = a.AssetType,
                    UnitName = a.Asset.Unit.UnitName,
                    Sector = a.Asset.Unit.Sector,
                    ProcessedStatus = a.ProcessedStatus,
                    IsVerified = a.IsVerified,
                    LastUpdate = a.LastUpdate
                })
                .ToListAsync();
            return result;
        }
    }
}
