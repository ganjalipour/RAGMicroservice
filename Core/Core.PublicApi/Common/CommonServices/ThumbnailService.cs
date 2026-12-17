//using Microsoft.Extensions.Localization;
//using
//.Common.IOC;
//using Moneyon.Fund.API.Common.Localization;

//namespace Moneyon.Fund.Domain.Common.Services;

//[AutoRegister(null, null, Lifetime = ServiceLifetime.Scoped)]
//public class ThumbnailService
//{
//    private readonly DocumentService _docService;
//    private readonly IStringLocalizer<DefaultIconResource> _staticImagesResource;


//    public ThumbnailService(DocumentService docService, IStringLocalizer<DefaultIconResource> taticImagesResource)
//    {
//        _docService = docService;
//        _staticImagesResource = taticImagesResource;
//    }

//    public async Task<ThumbnailDocumentRes> GetThumbnailDocument(GetThumbnailDocument req)
//    {
//        try
//        {
//            return await _docService.GetThumbnail(req);

//        }
//        catch (Exception)
//        {
//            string path = Path.Combine(Directory.GetCurrentDirectory() , "Resources\\defaultIcon.png");
//            var res = File.ReadAllBytes (path);

//            return new ThumbnailDocumentRes()
//            {
//                File = res,
//                ContentType = "image/png"
//            };
//        }
//    }
//}
