using WebApplication2.ModelViews.Member;

namespace WebApplication2.Service.Intefaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberIIndexModelView>> indexmember(bool tracked, CancellationToken ct);
        Task<MemberdetailModelView> MemberDetails(int id, CancellationToken ct);
        Task<UpdateMemberViewModel> GetMembertoupdate(int id, CancellationToken ct);
        Task<bool> UpdateMember(UpdateMemberViewModel updateMemberView,   CancellationToken ct);
        Task<MemberdetailModelView> GetMembertoDelete(int id, CancellationToken ct);
        Task<bool> DeleteMember(int id, CancellationToken ct);
        Task<bool> AddMember(CreateMemberViewModel CreateMember, CancellationToken ct);




    }
}
