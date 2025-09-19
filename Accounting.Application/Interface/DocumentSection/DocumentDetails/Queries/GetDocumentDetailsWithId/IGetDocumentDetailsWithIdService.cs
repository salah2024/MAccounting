using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsWithId;

public interface IGetDocumentDetailsWithIdService
{
    ResultDto<ResultDocumentDetailsDto> GetDocumentDetailsWithId(RequestDocumentDetailsDto Request);
}