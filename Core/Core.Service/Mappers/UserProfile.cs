using VatanAI.Core.Service.Models;
namespace VatanAI.Core.Service.Mappers;

public class UserProfile : Profile
{
    public UserProfile()
    {
        // Model to Entity mappings
        CreateMap<UserUpdateBasicInfoModel, User>();
        CreateMap<UserUpdateSocialNetworksModel, User>();

        // Entity to Event mappings
        CreateMap<User, BusinessCreatedEvent>();
        //CreateMap<User, UserSignedInEvent>();
    }
}

