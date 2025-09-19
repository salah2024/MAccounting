using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllPayingTypeForSellFactorInsert;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllPayingTypeForSellFactorInsert;

public class GetAllPayingTypeForSellFactorInsertService : IGetAllPayingTypeForSellFactorInsertService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllPayingTypeForSellFactorInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllPayingTypeForSellFactorInsertDto>> GetAllPayingTypeForSellFactorInsert(ResultGetTokenDto resultGetTokenDto)
    {
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        List<ResultGetAllPayingTypeForSellFactorInsertDto> result = _context.BaseInfos.OrderBy(x => x.Order)
            .Include(b => b.BaseInfoType).Where(bi => bi.BaseInfoType.Name.ToLower() == "sellfactorpayingtype")
            .Select(item => new ResultGetAllPayingTypeForSellFactorInsertDto()
            {
                PayingTypeId = item.ID,
                Name = item.Name,
                ShowName = item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : item.Name,
            }).ToList();
        return new ResultDto<List<ResultGetAllPayingTypeForSellFactorInsertDto>>()
        {
            IsSuccess = true,
            Message = "the list was return correctly",
            Data = result
        };
    }
}