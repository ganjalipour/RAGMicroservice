namespace VatanAI.Core.PublicApi.Controllers.User.Business;

using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

/// <summary>
/// Manage business documents.
/// </summary>
[ApiController]
[Authorize(Roles = AppClaimNames.BusinessOwner)]
[Route("core/user/business/documents")]
public class DocumentController(BusinessDocumentService documentService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<IEnumerable<DocumentDto>> ReadDocumentsAsync([FromQuery(Name = "type")] BusinessDocumentType? type)
    {
        var result = await documentService.ReadBusinessDocumentsAsync(BusinessMember.BusinessId, type);
        return Mapper.MapCollection<Document, DocumentDto>(result);
    }

    [HttpDelete("{id}")]
    public async Task DeleteDocumentAsync(int id)
    {
        await documentService.DeleteDocumentAsync(BusinessMember.BusinessId, id);
    }
}