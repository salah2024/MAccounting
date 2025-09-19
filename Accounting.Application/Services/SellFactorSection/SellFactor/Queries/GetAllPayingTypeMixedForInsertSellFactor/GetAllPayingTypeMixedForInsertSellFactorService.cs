using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllPayingTypeMixedForInsertSellFactor;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllPayingTypeMixedForInsertSellFactor;

public class GetAllPayingTypeMixedForInsertSellFactorService : IGetAllPayingTypeMixedForInsertSellFactorService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllPayingTypeMixedForInsertSellFactorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllPayingTypeMixedForInsertSellFactorDto>> GetAllPayingTypeMixedForInsertSellFactor(string LangId)
    {
        Guid LanguageId = Guid.Parse(LangId);
        List<ResultGetAllPayingTypeMixedForInsertSellFactorDto> result = _context.BaseInfos
            .Include(inc => inc.BaseInfoType).Where(b => b.BaseInfoType.Name.ToLower() == "sellfactorpayingtype").Select(
                item => new ResultGetAllPayingTypeMixedForInsertSellFactorDto()
                {
                    SellFactorPayingId = item.ID,
                    SellFactorPayingName = item.Name,
                    ShowSellFactorPayingName = item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? item.Name :
                        item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name,
                    //SellFactorPayingDescription = item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? item.Description :
                    //    item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description,
                }).ToList();
        return new ResultDto<List<ResultGetAllPayingTypeMixedForInsertSellFactorDto>>()
        {
            IsSuccess = true,
            Message = "the list was return correctly",
            Data = result
        };
    }
}