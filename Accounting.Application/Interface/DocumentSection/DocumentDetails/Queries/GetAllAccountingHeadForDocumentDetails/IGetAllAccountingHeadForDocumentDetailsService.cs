using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllAccountingHeadForDocumentDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetAllAccountingHeadForDocumentDetails;



public interface IGetAllAccountingHeadForDocumentDetailsService
{
    ResultDto<List<ResultGetAllAccountingHeadForDocumentDetailsDto>> GetAllAccountingHeadForDocumentDetails();
}