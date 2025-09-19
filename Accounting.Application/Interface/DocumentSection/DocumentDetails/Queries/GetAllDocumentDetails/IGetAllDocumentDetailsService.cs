using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;

public interface IGetAllDocumentDetailsService
{
    ResultDto<List<ResultGetAllDocumentDetailsDto>> GetAllDocumentDetails(RequestGetAllDocumentDetailsDto request);
}