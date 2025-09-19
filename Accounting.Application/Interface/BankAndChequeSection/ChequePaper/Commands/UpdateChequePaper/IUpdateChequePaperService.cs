using Accounting.Application.Services.BankAndChequeSection.ChequePaper.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Commands.UpdateChequePaper;

public interface IUpdateChequePaperService
{
    ResultDto UpdateChequePaper(UpdateChequePaperFrm request);
}