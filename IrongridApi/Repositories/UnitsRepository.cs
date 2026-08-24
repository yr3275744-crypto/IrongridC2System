using IrongridApi.Data;
using IrongridApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IrongridApi.Repositories
{
    public class UnitsRepository
    {
        public AppDbContext DbContext { get; set; }
        public UnitsRepository(AppDbContext dbContext)
        {
            DbContext = dbContext;
        }
        public async Task<bool> AddAsync(Unit unit)
        {
            DbContext.Units.Add(unit);
            await DbContext.SaveChangesAsync();
            return true;
        }
        public async Task<Unit?> GetByIdAsync(int id)
        {
            Unit? exist = await DbContext.Units
                .FindAsync(id);
            return exist;
        }
        public async Task<IEnumerable<Unit>> GetAllAsync()
        {
            var result = await DbContext.Units.ToListAsync();
            return result;
        }
    }
}
