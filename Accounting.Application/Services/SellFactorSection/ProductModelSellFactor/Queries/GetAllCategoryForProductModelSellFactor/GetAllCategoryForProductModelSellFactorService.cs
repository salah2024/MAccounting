using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryForProductModelSellFactor;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryForProductModelSellFactor;



public class GetAllCategoryForProductModelSellFactorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllCategoryForProductModelSellFactorService
{
    private IDataBaseContext _context = context;
    private Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<List<ResultGetAllCategoryForProductModelSellFactorDto>> GetAllCategoryForProductModelSellFactor()
    {
        var result = _context.Categories.Select(item => new ResultGetAllCategoryForProductModelSellFactorDto()
        {
            Id = item.ID,
            ParentId = item.ParentId,
            Code = item.Code,
            //Description = item.CategoryTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
            //                item.CategoryTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Description : item.Description,
            Name = item.CategoryTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                item.CategoryTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name : item.Name,
            IsActive = item.IsActive,
            IsNode = !item.Children.Any(xx => xx.ParentId == item.ID),
        }).ToList();

        return new ResultDto<List<ResultGetAllCategoryForProductModelSellFactorDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = result
        };
    }
}