using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.AccountingHeadSection.AccountingHeadTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Application.Interface.AccountingHeadSection.AccountingHeadTranslate.Commands.InsertAccountingHeadTranslate;
using Accounting.Domain.Entities.AccountingHead;

namespace Accounting.Application.Services.AccountingHeadSection.AccountingHeadTranslate.Commands.InsertAccountingHeadTranslate;

public class InsertAccountingHeadTranslateService : IInsertAccountingHeadTranslateService
{
    private IDataBaseContext _context;

    public InsertAccountingHeadTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertAccountingHeadTranslateDto> InsertAccountingHeadTranslate(NewAccountingHeadTranslateFrm reqFrm)
    {
        clsAccountingHeadTranslate AccountingHeadTranslate = new clsAccountingHeadTranslate
        {
            AccountingHeadId = reqFrm.AccountingHeadId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.AccountingHeadTranslates.Add(AccountingHeadTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertAccountingHeadTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertAccountingHeadTranslateDto
            {
                AccountingHeadTranslateId = AccountingHeadTranslate.ID
            },
        };
    }
}