using Accounting.Application.Interface.AccountingHeadSection.AccountingHeadTranslate.Commands.DeleteAccountingHeadTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.AccountingHeadSection.AccountingHeadTranslate.Commands.DeleteAccountingHeadTranslate;

public class DeleteAccountingHeadTranslateService: IDeleteAccountingHeadTranslateService
{
    private IDataBaseContext _context;

    public DeleteAccountingHeadTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteAccountingHeadTranslate(RequestDeleteAccountingHeadTranslateDto request)
    {
        var AccountingHeadTranslate = _context.AccountingHeadTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (AccountingHeadTranslate != null)
        {
            AccountingHeadTranslate.IsDeleted = true;
            AccountingHeadTranslate.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}