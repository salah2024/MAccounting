using Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.DeleteDocumentDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetails.Commands.DeleteDocumentDetails;

public interface IDeleteDocumentDetailsService
{
    public Task<ResultDto> DeleteDocumentDetails(RequestDeleteDocumentDetailsDto request);
}