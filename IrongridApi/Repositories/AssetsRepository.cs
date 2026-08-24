using IrongridApi.Data;
using IrongridApi.Models;
using IrongridApi.Models.DTOs;

namespace IrongridApi.Repositories
{
    public class AssetsRepository
    {
        public AppDbContext DbContext { get; set; }
        public UnitsRepository UnitsRepository { get; set; }
        public AssetsRepository(AppDbContext dbContext,
            UnitsRepository unitsRepository)
        {
            DbContext = dbContext;
            UnitsRepository = unitsRepository;
        }
        public async Task<Asset?> GetByIdAsync(int id)
        {
            Asset? exist = await DbContext.Assets
                .FindAsync(id);
            return exist;
        }
        public async Task<Asset?> UpdateAsync(int id, AssetFromClientDto asset)
        {
            var exist = await GetByIdAsync(id);
            if (exist == null)
            {
                return null;
            }
            exist.AssetType = asset.AssetType;
            exist.UnitId = asset.UnitId;
            exist.AssetSerial = asset.AssetSerial;
            await DbContext.SaveChangesAsync();
            return exist;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var exist = await GetByIdAsync(id);
            if (exist == null)
            {
                return false;
            }
            DbContext.Assets.Remove(exist);
            await DbContext.SaveChangesAsync();
            return true;
        }
    }
}
