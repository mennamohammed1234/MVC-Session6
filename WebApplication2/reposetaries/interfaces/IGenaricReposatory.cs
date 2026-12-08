using System.Linq.Expressions;
using WebApplication2.Entites;

namespace WebApplication2.reposetaries.interfaces
{
    public interface IGenaricReposatory<Tentity> where Tentity : Base
    {
        Task<IEnumerable<Tentity>> GetAllAsync(bool Tracked = false, CancellationToken ct = default);
        Task<IEnumerable<Tentity>> GetAllwithPredicAsync( Expression<Func<Tentity,bool>> pred ,bool Tracked = false, CancellationToken ct = default);
        Task<Tentity> getEntityAsync(Expression<Func<Tentity, bool>> prediction, CancellationToken ct);
        Task<Tentity> Getbyidasync(int id, CancellationToken ct = default);
        Task<int> UpdateasAsync(CancellationToken ct);
        Task<int> DeleteAsync(Tentity entity , CancellationToken ct);
        Task<int> AddAsync(Tentity entity, CancellationToken ct);
    }
}
