using Accounting.Application.Interface.AccountingHeadSection.AccountingHeadTranslate.Queries.GetAccountingHeadTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.AccountingHeadSection.AccountingHeadTranslate.Queries.GetAccountingHeadTranslateWithId;

public class GetAccountingHeadTranslateWithIdService: IGetAccountingHeadTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetAccountingHeadTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetAccountingHeadTranslateWithIdDto> GetAccountingHeadTranslateWithId(RequestGetAccountingHeadTranslateWithIdDto Request)
    {
        ResultGetAccountingHeadTranslateWithIdDto ResultPMT = _context.AccountingHeadTranslates.Where(x => x.ID == Request.AccountingHeadTranslateId)
            .Select(PMT => new ResultGetAccountingHeadTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetAccountingHeadTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
