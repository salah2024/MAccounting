using Accounting.Application.Services.DocumentSection.AccountingHead.Commands.DeleteAccountingHead;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.DeleteAccountingHead;

public interface IDeleteAccountingHeadService
{
    public ResultDto DeleteAccountingHead(RequestDeleteAccountingHeadDto request);
}