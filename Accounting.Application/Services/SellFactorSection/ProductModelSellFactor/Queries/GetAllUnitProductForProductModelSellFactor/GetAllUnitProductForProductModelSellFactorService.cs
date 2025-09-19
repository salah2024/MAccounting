using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllUnitProductForProductModelSellFactor;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllUnitProductForProductModelSellFactor;
public class GetAllUnitProductForProductModelSellFactorService(IDataBaseContext context,IHttpContextAccessor httpContextAccessor) : IGetAllUnitProductForProductModelSellFactorService
{
    private IDataBaseContext _context= context;
    private Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<List<ResultGetAllUnitProductForProductModelSellFactorDto>> 
        GetAllUnitProductForProductModelSellFactor(RequestGetAllUnitProductForProductModelSellFactorDto request)
    {
        var result = _context.ProductModelUnits
            .Include(c => c.BaseInfo)
            .ThenInclude(x => x.BaseInfoType)
            .Where(x => x.ProductModelId == request.ProductModelId)
            .Select(item => new ResultGetAllUnitProductForProductModelSellFactorDto()
            {
                UnitId = item.BaseInfo.ID,
                UnitBaseName = item.BaseInfo.Name,
                UnitName = item.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                    item.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name :
                    item.BaseInfo.Name,
                Level = item.Level,
                Count = item.Count
            }).OrderBy(o => o.Level).ToList();

        return new ResultDto<List<ResultGetAllUnitProductForProductModelSellFactorDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = result
        };
    }
}