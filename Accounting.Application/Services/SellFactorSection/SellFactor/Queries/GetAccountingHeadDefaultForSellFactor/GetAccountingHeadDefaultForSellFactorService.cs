using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAccountingHeadDefaultForSellFactor;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAccountingHeadDefaultForSellFactor;

public class GetAccountingHeadDefaultForSellFactorService : IGetAccountingHeadDefaultForSellFactorService
{
    private readonly IDataBaseContext _context;
    public GetAccountingHeadDefaultForSellFactorService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAccountingHeadDefaultForSellFactorDto>> GetAccountingHeadDefaultForSellFactor()
    {
        List<ResultGetAccountingHeadDefaultForSellFactorDto> lstAccountingHeadDefault = 
            _context.AccountingHeadDefaultForRecieptses.Include(x=>x.AccountingHead).Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("SellFactor"))
            .Select(p => new ResultGetAccountingHeadDefaultForSellFactorDto
            {
                AccountingHeadId = p.AccountingHeadId,
                QuestionSettingId = p.QuestionSettingId,
                QuestionSetting = p.QuestionSetting.Question,
                Abbreviation=p.QuestionSetting.Abbreviation,
                IsActive = p.IsActive,
                IsPerson = p.AccountingHead.IsPerson,
            }).ToList();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAccountingHeadDefaultForSellFactorDto>>()
        {
            Data = lstAccountingHeadDefault,
            IsSuccess = true,
            Message = strMessage,
            ListCount = lstAccountingHeadDefault.Count
        };
    }
}