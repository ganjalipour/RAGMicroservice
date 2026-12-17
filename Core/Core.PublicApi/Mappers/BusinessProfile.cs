namespace VatanAI.Core.PublicApi.Mappers;

public class BusinessProfile : Profile
{
    public BusinessProfile()
    {
        CreateMap<Business, BusinessDto>();
        CreateMap<BusinessDataItem, BusinessDataItemDto>();
        CreateMap<BusinessContacts, BusinessContactsDto>();
        CreateMap<BusinessLocation, BusinessLocationDto>()
        .ForMember(x => x.HasCoordinates, opt => opt.MapFrom(y => y.Coordinates != null));

        CreateMap<BusinessSchedule, BusinessScheduleDto>();
        //.ForMember(x => x.CityName, opt => opt.MapFrom(y => y.City!.EnglishName))
        //.ForMember(x => x.CountryName, opt => opt.MapFrom(y => y.City!.Country!.EnglishName));


        // profile.CreateMap<Business, BusinessShortDto>()
        //     .AfterMap<BusinessAfterMappingAction>();
        //
        // profile.CreateMap<Business, BusinessViewDto>()
        //     .ForMember(x => x.Website, opt => opt.MapFrom(src => src.Website))
        //     .AfterMap<BusinessAfterMappingAction>();
        //
        // profile.CreateMap<Business, BusinessViewForAdminDto>()
        //     .ForMember(x => x.Website, opt => opt.MapFrom(src => src.Website))
        //     .AfterMap<BusinessAfterMappingAction>();
    }
}

// internal class BusinessAfterMappingAction : IMappingAction<Business, BusinessShortDto>
// {
//     string botUserName;
//
//     public BusinessAfterMappingAction(AppConfigurationService configurationService)
//     {
//         botUserName = configurationService.TelegramUsersBotUserName;
//     }
//
//     public void Process(Business source, BusinessShortDto destination, ResolutionContext context)
//     {
//         destination.TelegramBotUrl = source.GetTelegramBotUrl(botUserName);
//     }
// }
