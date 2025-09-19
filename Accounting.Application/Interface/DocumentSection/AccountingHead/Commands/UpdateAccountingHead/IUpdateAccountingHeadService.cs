using Accounting.Application.Services.DocumentSection.AccountingHead.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.UpdateAccountingHead;

public interface IUpdateAccountingHeadService
{
    public ResultDto<List<ResultAccountingHeadInDocumentDto>> UpdateAccountingHead(UpdateAccountingHeadFrm reqFrm);
}