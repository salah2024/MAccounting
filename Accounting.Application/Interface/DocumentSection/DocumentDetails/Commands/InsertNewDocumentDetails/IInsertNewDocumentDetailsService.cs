using Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.InsertDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetails.InsertNewDocumentDetails;

public interface IInsertNewDocumentDetailsService
{
    ResultDto<ResultAddNewDocumentDetailsDto> InsertNewDocumentDetails(NewDocumentDetailsFrm request);
}