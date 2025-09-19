using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.AccountingHeadSection.AccountingHeadTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Application.Interface.AccountingHeadSection.AccountingHeadTranslate.Commands.UpdateAccountingHeadTranslate;

namespace Accounting.Application.Services.AccountingHeadSection.AccountingHeadTranslate.Commands.UpdateAccountingHeadTranslate;

public class UpdateAccountingHeadTranslateService: IUpdateAccountingHeadTranslateService
{
    private IDataBaseContext _context;
    public UpdateAccountingHeadTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateAccountingHeadTranslate(UpdateAccountingHeadTranslateFrm reqFrm)
    {
        var result = _context.AccountingHeadTranslates.FirstOrDefault(c => c.ID == reqFrm.AccountingHeadTranslateId);
        if (result != null)
        {
            result.Name = reqFrm.Name;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = DateTime.Now;
            result.LanguageId = reqFrm.LanguageId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "The record was not found"
            };
        }
    }
}