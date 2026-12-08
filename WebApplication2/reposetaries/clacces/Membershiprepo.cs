using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Dbcontext;
using WebApplication2.Entites;
using WebApplication2.reposetaries.clacces;

namespace WebApplication2.reposetaries.interfaces
{
    public class Membershiprepo : GenaricReposatory<Membership> , IMembershiprepocs
    {
        private Gymcontxt _gymcontext;
        public Membershiprepo(Gymcontxt gymcontext):base(gymcontext) 
        { _gymcontext = gymcontext; }
        public async Task<bool> inMembership(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            var membership = _gymcontext.Membership.AnyAsync(predicate, ct);
            return await membership;
        }
        public async Task<IEnumerable<Membership>> GetMemberShipsWithDetaols( CancellationToken ct = default)
        {
            var memberships = _gymcontext.Membership.Include(MEM => MEM.Member).Include(Mem => Mem.Plane).ToListAsync(ct);
            return await memberships;
        }

      public async  Task<DateTime?> GetLatestTimeMembership(int meberid, DateTime now, CancellationToken ct)
        {
            return await _gymcontext.Membership.Where(mem => mem.MemberId == meberid && mem.EndDate > now).MaxAsync(mem => mem.EndDate, ct);
        }
    }
}
