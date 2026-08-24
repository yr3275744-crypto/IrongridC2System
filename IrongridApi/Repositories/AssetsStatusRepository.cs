using IrongridApi.Data;
using IrongridApi.Models;
using IrongridApi.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace IrongridApi.Repositories
{
    public class AssetsStatusRepository
    {
        public AppDbContext DbContext { get; set; }
        public AssetsStatusRepository(AppDbContext dbContext,
            UnitsRepository unitsRepository)
        {
            DbContext = dbContext;
        }
        public async Task<IEnumerable<AssetWithStatusDto>> GetAllAsync()
        {
            
            var result = await DbContext.Assets
                .Select(a => new AssetWithStatusDto
                {
                    Id = a.Id,
                    UnitId= a.UnitId,
                    AssetSerial = a.AssetSerial,
                    AssetType = a.AssetType,
                    RawValue = a.AssetLiveStatus != null?a.AssetLiveStatus.RawValue : "unknown",
                    ProcessedStatus = a.AssetLiveStatus != null ? a.AssetLiveStatus.ProcessedStatus : "unknown",
                    IsVerified = a.AssetLiveStatus != null ? a.AssetLiveStatus.IsVerified : null,
                    LastUpdate = a.AssetLiveStatus != null ? a.AssetLiveStatus.LastUpdate : null
                })
                .ToListAsync();
            return result;
        }
        public async Task<AssetWithStatusDto?> GetByIdAsync(int id)
        {
            var result = await DbContext.Assets
                .Where(a => a.Id == id)
                .Select(a => new AssetWithStatusDto
                {
                    Id = a.Id,
                    UnitId = a.UnitId,
                    AssetSerial = a.AssetSerial,
                    AssetType = a.AssetType,
                    RawValue = a.AssetLiveStatus != null ? a.AssetLiveStatus.RawValue : "unknown",
                    ProcessedStatus = a.AssetLiveStatus != null ? a.AssetLiveStatus.ProcessedStatus : "unknown",
                    IsVerified = a.AssetLiveStatus != null ? a.AssetLiveStatus.IsVerified : null,
                    LastUpdate = a.AssetLiveStatus != null ? a.AssetLiveStatus.LastUpdate : null
                })
                .FirstOrDefaultAsync();
            return result;
        }
        public async Task<IEnumerable<AssetWithStatusDto>> GetByProcessedStatus(string processedStatus)
        {
            var result = await DbContext.AssetLiveStatus
                .Where(a => a.ProcessedStatus == processedStatus)
                .Select(a => new AssetWithStatusDto
                {
                    Id = a.AssetId,
                    UnitId = a.Asset.UnitId,
                    AssetSerial = a.Asset.AssetSerial,
                    AssetType = a.Asset.AssetType,
                    RawValue = a.RawValue,
                    ProcessedStatus = a.ProcessedStatus,
                    IsVerified = a.IsVerified,
                    LastUpdate = a.LastUpdate
                })
                .ToListAsync();
            return result;
        }
    }
}
