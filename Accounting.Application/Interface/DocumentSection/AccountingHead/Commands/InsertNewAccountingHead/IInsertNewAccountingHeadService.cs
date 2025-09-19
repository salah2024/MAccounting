using Accounting.Application.Services.DocumentSection.AccountingHead.Commands.InsertNewAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.InsertNewAccountingHead;

public interface IInsertNewAccountingHeadService
{
    ResultDto<ResultAddNewAccountingHeadDto> InsertNewAccountingHead(NewAccountingHeadFrm request);
}