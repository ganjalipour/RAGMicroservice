using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Grpc.Core;
namespace VatanAI.Core.InternalApi.Endpoints;

public class DocumentGrpcEndpoint(CoreDbContext db, IMapper mapper) : DocumentGrpcService.DocumentGrpcServiceBase
{
    public override async Task<HasDocumentOfTypeReply> HasDocumentWithType(HasDocumentOfTypeRequest request, ServerCallContext context)
    {
        var documentType = (BusinessDocumentType)request.DocumentType;
        var result = await db.Documents.AnyAsync(x => x.BusinessId == request.BusinessId && x.Type == documentType);
        return new() { Result = result };
    }
}
