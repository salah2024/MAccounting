using Accounting.Application.Services.AccountingHeadSection.AccountingHeadTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.AccountingHeadSection.AccountingHeadTranslate.Commands.UpdateAccountingHeadTranslate;

public interface IUpdateAccountingHeadTranslateService
{
    ResultDto UpdateAccountingHeadTranslate(UpdateAccountingHeadTranslateFrm reqFrm);
}