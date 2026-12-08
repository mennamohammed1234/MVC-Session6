using AutoMapper;
using System.Collections;
using WebApplication2.Entites;
using WebApplication2.ModelViews.Member;
using WebApplication2.reposetaries.interfaces;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Service.clacss
{
    public class MemberService:IMemberService
    {
        private IMapper _mapper;
        private IMemberRepo _memberRepo;
        private IMembershiprepocs _membershipRepo;
        private IAttachment _attachment;

        public MemberService(IMemberRepo memberRepo , IMembershiprepocs membershiprepocs ,IAttachment attachment, IMapper mapper) {

            _mapper=mapper;
            _memberRepo=memberRepo;
            _membershipRepo=membershiprepocs;
            _attachment = attachment;
        }

        public async Task<IEnumerable<MemberIIndexModelView>> indexmember(bool tracked, CancellationToken ct)
        {
           var members=await _memberRepo.GetAllAsync(tracked, ct);
            if (members == null)
            {
                return null;
            }
           var memermodelvie =  _mapper.Map<IEnumerable<MemberIIndexModelView>>(members);
            return memermodelvie;

        }

       public async Task<MemberdetailModelView> MemberDetails(int id, CancellationToken ct)
        {
            var member = await _memberRepo.getEntityAsync(m => m.Id == id, ct);
            if (member == null) return null;
            var memberviewmodel = _mapper.Map<MemberdetailModelView>(member);
            return memberviewmodel;
        }

      public async  Task<UpdateMemberViewModel> GetMembertoupdate(int id, CancellationToken ct)
        {
            var member =await _memberRepo.Getbyidasync(id, ct);
            if (member == null) return null;

        var  memberviewmodel = _mapper.Map<UpdateMemberViewModel>(member);

            return  memberviewmodel;

        }

      public async Task<bool>  UpdateMember( UpdateMemberViewModel updateMemberView, CancellationToken ct)
        {
            var member =await _memberRepo.Getbyidasync(updateMemberView.Id, ct);
            if(member == null) return false;

         if(await _memberRepo.getEntityAsync(member=>member.Email==updateMemberView.Email &member.Id!=updateMemberView.Id,ct)!=null)
                return false;
         if (await _memberRepo.getEntityAsync(member => member.Phone == updateMemberView.Phone & member.Id != updateMemberView.Id, ct) != null)
                return false;

         var stream=updateMemberView.photo.OpenReadStream();
            var filename=updateMemberView.photo.FileName;
            var filepath =await _attachment.uploadfile(stream, filename, "photos", ct);
        var member1= _mapper .Map(updateMemberView,member);
            member1.Photo = filepath;
            await _memberRepo.UpdateasAsync(ct);
            return true;
         
        }

    

       
      public async  Task < MemberdetailModelView> GetMembertoDelete(int id, CancellationToken ct)
        {
            var member = await _memberRepo.Getbyidasync(id, ct);
            if (member == null) return null;

            var memberviewmodel = _mapper.Map<MemberdetailModelView>(member);

            return memberviewmodel;
        }

       public async Task<bool> DeleteMember(int id, CancellationToken ct)
        {
          var member=await  _memberRepo.Getbyidasync (id, ct);
          if( member == null) return false;


          if(await _membershipRepo.getEntityAsync(mem=>mem.MemberId==member.Id, ct) != null) return false;

          return  await _memberRepo.DeleteAsync(member, ct) > 0;


        }

        public async Task<bool> AddMember(CreateMemberViewModel CreateMember, CancellationToken ct)
        {
           if(CreateMember==null )return false;
           var stream=CreateMember.photo.OpenReadStream();
           var filename=CreateMember.photo.FileName;
            var filepath =await  _attachment.uploadfile(stream, filename, "Photos", ct);
           var member=_mapper.Map<Member>(CreateMember);
            member.Photo = filepath;
           return await _memberRepo.AddAsync(member, ct) > 0;
        }
    }
}
