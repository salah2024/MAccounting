using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllVisitorPoorsantForProductModelSellFactorInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllVisitorPoorsantForProductModelSellFactorInsert;



public class GetAllVisitorPoorsantTypeForProductModelSellFactorInsertService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllVisitorPoorsantTypeForProductModelSellFactorInsertService
{
    private IDataBaseContext _context = context;
    private Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<List<ResultGetAllVisitorPoorsantTypeForProductModelSellFactorInsertDto>> GetAllVisitorPoorsantTypeForProductModelSellFactorInsert()
    {
        var result = _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(i => i.BaseInfoType.Name.ToLower() == "currencyorpercenttype").Select(item =>
                new ResultGetAllVisitorPoorsantTypeForProductModelSellFactorInsertDto()
                {
                    OffOnSellFactorTypeId = item.ID,
                    Name = item.Name,
                    ShowName = item.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                        item.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == languageId).Name : item.Name,
                    //Description = item.Description
                }).ToList();
        return new ResultDto<List<ResultGetAllVisitorPoorsantTypeForProductModelSellFactorInsertDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"the list was return successfully",
            Data = result
        };
    }
}