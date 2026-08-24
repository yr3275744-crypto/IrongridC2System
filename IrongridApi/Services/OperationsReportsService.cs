using IrongridApi.Data;
using IrongridApi.Models;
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
        public async Task<IEnumerable<AssetsByUnitDto>?> AssetsByUnits(int unitId)
        {
            var exist = await DbContext.Units.FindAsync(unitId);
            if (exist == null)
            {
                return null;
            }
            List<AssetsByUnitDto> assets = await DbContext.Assets
                .Where(a => a.UnitId == unitId)
                .Select(a => new AssetsByUnitDto
                {
                    AssetId = a.Id,
                    AssetSerial = a.AssetSerial,
                    AssetType = a.AssetType,
                    ProcessedStatus = a.AssetLiveStatus != null ?
                    a.AssetLiveStatus.ProcessedStatus
                    : "unknown",
                    IsVerified = a.AssetLiveStatus != null ?
                    a.AssetLiveStatus.IsVerified : null,
                    LastUpdate = a.AssetLiveStatus != null ?
                    a.AssetLiveStatus.LastUpdate
                    : null
                })
                .ToListAsync();
            return assets;
        }
        public async Task<IEnumerable<SummaryByUnitDto>> SummaryByUnit()
        {
            var result = await DbContext.Units
                .Select(u => new SummaryByUnitDto
                {
                    UnitId = u.Id,
                    UnitName = u.UnitName,
                    Sector = u.Sector,
                    TotalAssets = u.Assets
                        .Count(),
                    StableAssets = u.Assets
                        .Count(a => a.AssetLiveStatus != null &&
                        a.AssetLiveStatus.ProcessedStatus == "Stable"),
                    WarningAssets = u.Assets
                        .Count(a => a.AssetLiveStatus != null &&
                        a.AssetLiveStatus.ProcessedStatus == "Warning"),
                    // I think a weapon is not verified if there is no report on it,
                    // and even if the report exists but is not verified.
                    UnverifiedAssets = u.Assets
                        .Count(a => a.AssetLiveStatus == null ||
                        a.AssetLiveStatus.IsVerified == false)
                })
                .ToListAsync();
            return result;
        }
    }
}
