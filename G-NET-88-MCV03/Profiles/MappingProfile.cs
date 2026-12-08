//using AutoMapper;
//using GymManagementSystemG02.Entities;
//using Microsoft.EntityFrameworkCore.ChangeTracking;

//namespace G-NET-88-MCV03.Profiles
//{
//    public class MappingProfile : Profile
//{
//    public MappingProfile()
//    {
//        MapMember();
//    }

//    private void MapMember()
//    {
//        CreateMap<Member, MemberViewModel>()
//            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

//        CreateMap<Member, MemberDetailsViewModel>()
//            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} -{src.Address.City}"))
//            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.Select(mp => mp.Plan.Name).FirstOrDefault()))
//            .ForMember(d => d.MembershipStartDate,
//                o => o.MapFrom(s => s.MemberSubscriptions.Any()
//                    ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
//            .ForMember(d => d.MembershipEndDate,
//                o => o.MapFrom(s => s.MemberSubscriptions.Any()
//                    ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
//            .ForMember(d => d.MembershipStatus, o => o.Ignore());

//        CreateMap<Member, UpdateMemberViewModel>()
//    .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
//    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
//    .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));


//private void MapMemberships()
//{
//    CreateMap<Membership, MembershipViewModel>()
//        .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
//        .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

//    CreateMap<Member, MemberSelectListViewModel>();
//    CreateMap<Plan, PlanSelectListViewModel>();
//}
//}
//}
//}
