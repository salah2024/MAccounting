using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllOffTypeForSellFactorInsert;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllOffTypeForSellFactorInsert;

public class GetAllOffTypeForSellFactorInsertService : IGetAllOffTypeForSellFactorInsertService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllOffTypeForSellFactorInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllOffTypeForSellFactorInsertDto>> GetAllOffTypeForSellFactorInsert(ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        List<ResultGetAllOffTypeForSellFactorInsertDto> result = _context.BaseInfos.Include(b => b.BaseInfoType)
            .Where(i => i.BaseInfoType.Name.ToLower() == "currencyorpercenttype").Select(item =>
                new ResultGetAllOffTypeForSellFactorInsertDto()
                {
                    OffOnSellFactorTypeId = item.ID,
                    Name = item.Name,
                    ShowName = item.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                           item.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name : item.Name,
                }).ToList();
        return new ResultDto<List<ResultGetAllOffTypeForSellFactorInsertDto>>()
        {
            IsSuccess = true,
            Message = "the list was return successfully",
            Data = result
        };
    }
}