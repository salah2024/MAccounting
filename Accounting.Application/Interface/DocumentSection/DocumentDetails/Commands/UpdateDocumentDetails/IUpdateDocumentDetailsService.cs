using Accounting.Application.Services.DocumentSection.DocumentDetails.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.DocumentDetails.Commands.UpdateDocumentDetails;

public interface IUpdateDocumentDetailsService
{
    public ResultDto UpdateDocumentDetails(UpdateDocumentDetailsFrm reqFrm);
}