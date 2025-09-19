using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllOffTypeForProductModelSellFactorInsert;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllOffTypeForProductModelSellFactorInsert;

public class GetAllOffTypeForProductModelSellFactorInsertService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllOffTypeForProductModelSellFactorInsertService
{
    private IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();

    public ResultDto<List<ResultGetAllOffTypeForProductModelSellFactorInsertDto>> GetAllOffForProductModelSellFactorInsert()
    {
        var result = _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(i => i.BaseInfoType.Name.ToLower() == "currencyorpercenttype").Select(item =>
                new ResultGetAllOffTypeForProductModelSellFactorInsertDto()
                {
                    OffOnSellFactorTypeId = item.ID,
                    Name = item.Name,
                    ShowName = item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? item.Name :
                        item.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                }).ToList();
        return new ResultDto<List<ResultGetAllOffTypeForProductModelSellFactorInsertDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"the list was return successfully",
            Data = result
        };
    }
}