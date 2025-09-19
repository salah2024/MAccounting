using Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithDocumentId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Documents.Queries.GetDocumentWithId;

public interface IGetDocumentWithDocumentIdService
{
    public ResultDto<ResultGetDocumentWithDocumentIdDto> GetDocumentWithDocumentId(RequestGetDocumentWithDocumentIdDto Request);
}