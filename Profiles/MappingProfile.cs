using AutoMapper;
using Gym_Project.Entites;      
using Gym_Project.ViewModels.Member;
using Gym_Project.ViewModels.Membership;
using Gym_Project.ViewModels.Session;
using Gym_Project.ViewModels.Trainer;

namespace Gym_Project.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            SessionMapping();
            MembershipMapping();

        }
        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(vm => vm.Gender, opt => opt.MapFrom(m => m.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    Country = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.Country));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name , opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.Country = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });

  
        }
        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
              .ForMember(vm => vm.Gender, opt => opt.MapFrom(t => t.Gender.ToString()))
              .ForMember(vm => vm.DateOfBirth, opt => opt.MapFrom(t => t.DOB.ToString("yyyy-MM-dd")))
              .ForMember(vm => vm.Address, opt => opt.MapFrom(t => $"{t.Address.BuildingNumber} - {t.Address.Street} - {t.Address.Country}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
              .ForMember(vm => vm.Specialty, opt => opt.MapFrom(t => t.Specialties.ToString()))
              .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
              {
                  BuildingNumber = src.BuildingNumber,
                  Street = src.Street,
                  Country = src.City
              }));

            CreateMap<Trainer , TrainerToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.Country));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
               .ForMember(D => D.Name, opt => opt.Ignore())
               .ForMember(dest => dest.Specialty, opt => opt.MapFrom(src => src.Specialties))
               .AfterMap((src, dest) =>
               {
                   dest.Address.BuildingNumber = src.BuildingNumber;
                   dest.Address.Street = src.Street;
                   dest.Address.Country = src.City;
                   dest.UpdatedAt = DateTime.Now;
               });



        }
        private void MembershipMapping() 
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(M => M.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(P => P.PlanName, opt => opt.MapFrom(S => S.Plan.Name));

            CreateMap<Plan, PlanSelectListViewModel>();
            CreateMap<Member, MemberSelectListViewModel>();
        }
        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(S => S.TrainerName, opt => opt.MapFrom(S => S.Trainer.Name));

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();
        }
    }
}
