//using VatanAI.Core.Entity.Entities;
//using VatanAI.Core.PublicApi.Dto;
//using VatanAI.Core.Service.Models;
//using VatanAI.Core.Service.Services;
//using VatanAI.Shared.Common.VatanAI;

//namespace VatanAI.Core.PublicApi.Controllers.User.Business;

///// <summary>
///// Manage business AI knowledge base documents.
///// These documets are stored in private bucket and cannot be accessed directly, suitable for AI training or knowledge base.
///// </summary>
//[ApiController]
//[Authorize(Roles = AppClaimNames.BusinessOwner)]
//[Route("core/user/business/ai-documents")]
//public class AiDocumentController(BusinessAIDocumentService businessAIDocumentService, ObjectMetadataService objectMetadataService) : AppControllerBase
//{
//    [HttpGet("")]
//    public async Task<DataResult<ObjectMetadataDto>> ReadDocumentsAsync([FromQuery] DataRequest request)
//    {
//        var result = await objectMetadataService.ReadBusinessDocumentsAsync(UserIdentity.BusinessId!.Value, request, BusinessDocumentType.BusinessProductsAndServices);
//        return Mapper.MapDataResult<Document, ObjectMetadataDto>(result);
//    }

//    [HttpPost("")]
//    public async Task CreateDocumentAsync([FromForm] CreateBusinessAiDocumentModel model, CancellationToken cancellationToken)
//    {
//        try
//        {
//            await businessAIDocumentService.CreateDocumentAsync(UserIdentity.BusinessId!.Value, model, cancellationToken);
//        }
//        catch (Exception ex)
//        {

//        }

//    }

//    [HttpPut("")]
//    public async Task EditDocumentAsync(EditBusinessAiDocumentModel model)
//    {
//        await businessAIDocumentService.EditDocumentAsync(UserIdentity.BusinessId!.Value, model);
//    }

//    [HttpDelete("{objectMetadataId}")]
//    public async Task DeleteDocumentAsync(int objectMetadataId)
//    {
//        await businessAIDocumentService.DeleteDocumentAsync(UserIdentity.BusinessId!.Value, objectMetadataId);
//    }
//}