using Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Documents.Queries.GetDocumentWithId;

public interface IGetDocumentWithIdService
{
    public ResultDto<ResultDocumentDto> GetDocumentWithId(RequestDocumentDto Request);
}