using AutoMapper;
using AutoMapper.Execution;
    using WebApplication2.Entites;
using WebApplication2.ModelViews.Member;
using WebApplication2.ModelViews.MemberShip;
using WebApplication2.ModelViews.plane;
using WebApplication2.ModelViews.Trainer;
namespace WebApplication2.Profils
{
    public class Profile: AutoMapper.Profile
    {
        public Profile() {
            membermapper();
            trainermapper();
            Membershipmapper();
           
        }
        private void membermapper()
        {
            CreateMap<Entites.Member, MemberIIndexModelView>().ForMember(des => des.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Entites.Member, MemberdetailModelView>().ForMember(des => des.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
       .ForMember(des => des.Adress, opt => opt.MapFrom(src => $"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"))
       .ForMember(des => des.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString()))
       .ForMember(des => des.planName, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().Plane.Name))
       .ForMember(des => des.Membershipstatus, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().Status))
   .ForMember(des => des.MembershipStartdate, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().StartDate))
   .ForMember(des => des.MembershipEnddate, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().EndDate));

            CreateMap<Entites.Member, UpdateMemberViewModel>().ForMember(des => des.BuildingNumber, opt => opt.MapFrom(src => src.Adress.BuildingNumber))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.Adress.City))
                .ForMember(des => des.Street, opt => opt.MapFrom(src => src.Adress.Street));

            CreateMap<UpdateMemberViewModel, Entites.Member>().ForMember(des => des.Adress, opt => opt.MapFrom(src => new Adress
            {

                City = src.City,
                BuildingNumber = src.BuildingNumber,
                Street = src.Street,

            }));

            CreateMap<CreateMemberViewModel, Entites.Member>().ForMember(des => des.Adress, opt => opt.MapFrom(src => new Adress
            {

                Street = src.Street,
                City = src.City,
                BuildingNumber = src.BuildingNumber,


            })).ForMember(des => des.DateOfBirth, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)));

        }
       private void trainermapper()
        {
            CreateMap< Trainer, TrainerViewModel>().ForMember(des => des.Adress, opt => opt.
            MapFrom(src => $"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"))
                .ForMember(des => des.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()));

            CreateMap<CreateTrainerViewModel, Trainer>().ForMember(des => des.Adress, opt => opt.
           MapFrom(src =>new Adress() { Street=src.Street , BuildingNumber=src.BuildingNumber, City=src.City} ))
                .ForMember(des => des.DateOfBirth, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)));

            CreateMap<Trainer, TrainerDetailsViewModel>().ForMember(des => des.Adress, opt => opt.
                MapFrom(src => $"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"))
                    .ForMember(des => des.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
                    .ForMember(des => des.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Trainer, EditTrainerViewModel>().ForMember(des => des.BuildingNumber, opt => opt.MapFrom(src => src.Adress.BuildingNumber)).
                ForMember(des => des.City, opt => opt.MapFrom(src => src.Adress.City)).
                ForMember(des => des.Street, opt => opt.MapFrom(src => src.Adress.Street));

            CreateMap<EditTrainerViewModel, Trainer>().ForMember(des => des.Adress, opt => opt.
       MapFrom(src => new Adress() { Street = src.Street, BuildingNumber = src.BuildingNumber, City = src.City }));
            CreateMap<Trainer, DeleteTrainerModelView>();
            CreateMap< DeleteTrainerModelView,Trainer>();



        }
        private void Membershipmapper()
        {
            CreateMap<Trainer, TrainerViewModel>().ForMember(des => des.Adress, opt => opt.
            MapFrom(src => $"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"))
                .ForMember(des => des.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()));
            CreateMap<Membership, MembershipViewModel>().ForMember(des => des.PlaneName, opt => opt.MapFrom(src => src.Plane.Name))
               .ForMember(des => des.MemberName, opt => opt.MapFrom(src => src.Member.Name));

            CreateMap<Plane, PlanelistModelView>();
            CreateMap<Entites.Member, Mmeberlistviewmodel>();

        }
    }
}
