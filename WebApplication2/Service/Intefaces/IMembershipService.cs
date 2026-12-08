using AutoMapper;
using System.Linq.Expressions;
using WebApplication2.ModelViews.Member;
using WebApplication2.ModelViews.MemberShip;
using WebApplication2.ModelViews.plane;

namespace WebApplication2.Service.Intefaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetallMemberships(CancellationToken ct);
        Task<IEnumerable<PlanelistModelView>> GetplanList(CancellationToken ct);
        Task<IEnumerable<Mmeberlistviewmodel>> GetMemberList(CancellationToken ct);
        Task<bool> AddMember(CreateMemberShipViewModel CreateMember, CancellationToken ct);
        Task<bool> Cancel(int id, CancellationToken ct);
    }
}
