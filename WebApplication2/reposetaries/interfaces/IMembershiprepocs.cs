using System.Linq.Expressions;
using WebApplication2.Entites;

namespace WebApplication2.reposetaries.interfaces
{
    public interface IMembershiprepocs:IGenaricReposatory<Membership>
    {

        Task<bool>inMembership(Expression<Func<Membership, bool>> predicate,CancellationToken ct=default);
        Task<IEnumerable<Membership>> GetMemberShipsWithDetaols(CancellationToken ct = default);

        Task<DateTime?> GetLatestTimeMembership(int meberid,DateTime now,  CancellationToken ct);
    }
}
