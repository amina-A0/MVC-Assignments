using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels;

namespace GymManagement.Mapping;

public class GymProfile : Profile
{
    public GymProfile()
    {
        CreateMap<Session, SessionForm>();
        CreateMap<SessionForm, Session>(MemberList.None);
        CreateMap<Session, SessionViewModel>()
            .ForMember(v => v.Status, o => o.Ignore());
        CreateMap<Plan, PlanViewModel>();
        CreateMap<Plan, UpdatePlanViewModel>()
            .ForMember(v => v.PlanName, o => o.MapFrom(p => p.Name));

        CreateMap<Member, MemberViewModel>();
        CreateMap<Member, MemberDetailsViewModel>(MemberList.None)
            .ForMember(v => v.DateOfBirth, o => o.MapFrom(x => x.DateOfBirth.ToString("dd MMM yyyy")))
            .ForMember(v => v.Address, o => o.MapFrom(x =>
                $"{x.Address.BuildingNumber} - {x.Address.Street} - {x.Address.City}"));
        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(v => v.PhotoFile, o => o.Ignore())
            .ForMember(v => v.BuildingNumber, o => o.MapFrom(x => x.Address.BuildingNumber))
            .ForMember(v => v.City, o => o.MapFrom(x => x.Address.City))
            .ForMember(v => v.Street, o => o.MapFrom(x => x.Address.Street));
        CreateMap<UpdateMemberViewModel, Address>();
        CreateMap<CreateMemberViewModel, Member>(MemberList.None)
            .ForMember(x => x.Address, o => o.MapFrom(v => v));
        CreateMap<UpdateMemberViewModel, Member>(MemberList.None)
            .ForMember(x => x.Address, o => o.MapFrom(v => v));

        CreateMap<Trainer, TrainerViewModel>();
        CreateMap<Trainer, TrainerDetailsViewModel>(MemberList.None)
            .ForMember(v => v.DateOfBirth, o => o.MapFrom(x => x.DateOfBirth.ToString("dd MMM yyyy")))
            .ForMember(v => v.Address, o => o.MapFrom(x =>
                $"{x.Address.BuildingNumber} - {x.Address.Street} - {x.Address.City}"));
        CreateMap<Trainer, UpdateTrainerViewModel>()
            .ForMember(v => v.BuildingNumber, o => o.MapFrom(x => x.Address.BuildingNumber))
            .ForMember(v => v.City, o => o.MapFrom(x => x.Address.City))
            .ForMember(v => v.Street, o => o.MapFrom(x => x.Address.Street));
        CreateMap<UpdateTrainerViewModel, Address>();
        CreateMap<CreateTrainerViewModel, Trainer>(MemberList.None)
            .ForMember(x => x.Address, o => o.MapFrom(v => v));
        CreateMap<UpdateTrainerViewModel, Trainer>(MemberList.None)
            .ForMember(x => x.Address, o => o.MapFrom(v => v));
    }
}
