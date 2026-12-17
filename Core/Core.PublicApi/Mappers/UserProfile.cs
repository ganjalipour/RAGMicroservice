using VatanAI.Shared.Common.VatanAIApplication.Authentication.UserIdentity;

namespace VatanAI.Core.PublicApi.Mappers;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserIdentityBase>();
        CreateMap<User, UserDto>();
        //.ForMember(x => x.RoleClaimNames, opt => opt.MapFrom(y => y.Roles.Select(x => x.ClaimName)));

        CreateMap<User, UserProfileDto>();
        CreateMap<User, UserDto>();
        //     .ForMember(x => x.Claims, opt => opt.MapFrom<UserClaimsResolver>());

        // CreateMap<User, UserViewForAdminDto>()
        //     .ForMember(x => x.Claims, opt => opt.MapFrom<UserClaimsResolver>());
    }
}

// internal class UserClaimsResolver : IValueResolver<User, UserViewDto, ICollection<string>>
// {
//     public ICollection<string> Resolve(User source, UserViewDto destination, ICollection<string> destMember, ResolutionContext context)
//     {
//         var claims = source.Roles.Select(x => x.Name).ToList();
//         if (source.OwnedStoreId.HasValue)
//         {
//             claims.Add("SO");
//         }
//
//         return claims;
//     }
// }