using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Dbcontext;
using WebApplication2.Entites;
using WebApplication2.reposetaries.interfaces;

namespace WebApplication2.reposetaries.clacces
{
    public class GenaricReposatory<Tentity>:IGenaricReposatory<Tentity> where Tentity : Base
    {
        private Gymcontxt _context;
        private readonly DbSet<Tentity> _dbSet;

        public GenaricReposatory(Gymcontxt context)
        {
            _context=context;
            _dbSet = _context.Set<Tentity>();
        }

        public async Task<IEnumerable<Tentity>> GetAllAsync(bool Tracked = false, CancellationToken ct = default)
        {
            IQueryable<Tentity> iq = _dbSet;

            if (Tracked) return await iq.AsNoTracking().ToListAsync(ct);
            return await iq.ToListAsync(ct);
        
        }

        public  async Task<Tentity?> Getbyidasync(int id, CancellationToken ct = default)
        {
            return await _dbSet.FindAsync(id, ct);
        }

        public async Task<Tentity?> getEntityAsync(Expression<Func<Tentity, bool>> prediction, CancellationToken ct)
        {
          return await _dbSet.FirstOrDefaultAsync(prediction, ct);
        }

        public async Task<int> UpdateasAsync(CancellationToken ct)
        {
            return await saveacanges(ct);
        }
        private async Task<int> saveacanges(CancellationToken ct=default )
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch
            {

                return 0;
            }
        }

      public async  Task<int> DeleteAsync(Tentity entity, CancellationToken ct)
        {
            _dbSet.Remove(entity);
          return await saveacanges(ct);
     
        }

      public async  Task<int> AddAsync(Tentity entity, CancellationToken ct)
        {
           await _dbSet.AddAsync(entity, ct);
            return await saveacanges(ct);
        }

      public async  Task<IEnumerable<Tentity>> GetAllwithPredicAsync(Expression<Func<Tentity, bool>> pred, bool Tracked, CancellationToken ct)
        {
            if(Tracked) return await _dbSet.Where(pred).ToListAsync(ct);
            return await _dbSet.AsNoTracking().Where(pred).ToListAsync(ct);

        }
    }
}
