using AutoMapper;
using System.Globalization;
using WebApplication2.Entites;
using WebApplication2.ModelViews.Member;
using WebApplication2.ModelViews.MemberShip;
using WebApplication2.ModelViews.plane;
using WebApplication2.reposetaries.interfaces;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Service.clacss
{
    public class MembershipService : IMembershipService
    {
        private IMembershiprepocs _mebershiprepo;
        private IMemberRepo _memberRepo;
        private Iplan _planRepo;
        private IMapper _mapper;

        public MembershipService(IMembershiprepocs membershiprepo,IMemberRepo memberRepo,Iplan planrepo,  IMapper mapper)
        {
            _mebershiprepo= membershiprepo;
            _memberRepo=memberRepo;
            _planRepo=planrepo;
            _mapper= mapper;
        }
        public async Task<IEnumerable<MembershipViewModel>?> GetallMemberships(CancellationToken ct)
        {
           var members= await _mebershiprepo.GetMemberShipsWithDetaols(ct);
            if (members == null) return null;
            return _mapper.Map<IEnumerable<MembershipViewModel>>(members);
        }

       public async Task<IEnumerable<Mmeberlistviewmodel>?> GetMemberList(CancellationToken ct)
        {
            var members =  await _memberRepo.GetAllAsync(ct: ct);
            if (members == null) return null;

            return _mapper.Map<IEnumerable< Mmeberlistviewmodel>>(members);

        }

      public async   Task<IEnumerable<PlanelistModelView>?> GetplanList(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllwithPredicAsync(p => p.IsActive);
            if (plans == null) return null;

            return _mapper.Map<IEnumerable<PlanelistModelView>>(plans);
        }

        public async Task<bool> AddMember(CreateMemberShipViewModel CreateMember, CancellationToken ct)
        {
            var member =  await _memberRepo.Getbyidasync(CreateMember.MemberId, ct);
            if (member == null) return false;

            var plan =await  _planRepo.Getbyidasync(CreateMember.PlanId, ct);
            if (plan == null) return false;

            if (!plan.IsActive) return false;
            if (CreateMember.StartDate < DateTime.Now.Date) return false;
            var startdate = CreateMember?.StartDate ?? DateTime.Now;

          if(startdate<await _mebershiprepo.GetLatestTimeMembership(CreateMember.MemberId, DateTime.Now, ct))
            {
                startdate = await _mebershiprepo.GetLatestTimeMembership(CreateMember.MemberId, DateTime.Now, ct) ?? DateTime.Now;
            }

            var membership = new Membership()
            {
                MemberId = CreateMember.MemberId,
                PlaneId = CreateMember.PlanId,
                StartDate = startdate,
                EndDate = startdate.AddDays(plan.DurationDays)
            };

            return await _mebershiprepo.AddAsync  (membership, ct) > 0;
        }

       public async Task<bool>Cancel(int id, CancellationToken ct)
        {
            var membership = await _mebershiprepo.getEntityAsync(mem => mem.MemberId == id, ct);
            if(membership == null) return false;

            if(membership.Status== "Active")
            {
                membership.EndDate=DateTime.Now;
                return await _mebershiprepo.UpdateasAsync(ct) > 0;
            }
            return await _mebershiprepo.DeleteAsync(membership, ct) > 0;
        }
    }
}
