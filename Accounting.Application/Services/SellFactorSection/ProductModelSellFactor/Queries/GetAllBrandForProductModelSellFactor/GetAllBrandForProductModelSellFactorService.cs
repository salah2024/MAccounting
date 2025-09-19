using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllBrandForProductModelSellFactor;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllBrandForProductModelSellFactor;
public class GetAllBrandForProductModelSellFactorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllBrandForProductModelSellFactorService
{
    private IDataBaseContext _context = context;
    private Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<List<ResultBrandForProductModelSellFactorDto>> GetAllBrandForProductModelSellFactor()
    {
        var BrandInfo = _context.Brands
            .Select(x => new ResultBrandForProductModelSellFactorDto()
            {
                Id = x.ID,
                Name = x.BrandTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                    x.BrandTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name :
                    x.Name,
                Order = x.Order
            }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultBrandForProductModelSellFactorDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = BrandInfo,
            ListCount = BrandInfo.Count()
        };
    }
}