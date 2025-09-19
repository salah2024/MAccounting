using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetCategoryForPMSHR;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetCategoryForPMSHR;

public class GetCategoryForPMSHRService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetCategoryForPMSHRService
{
    private IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    public ResultDto<List<ResultGetCategoryForPMSHRDto>> GetCategoryForPMSHR()
    {
        var AllCategory = _context.Categories.Where(x => x.IsActive == true).Select(x => new ResultGetCategoryForPMSHRDto()
        {
            ParentId = x.ParentId,
            CategoryId = x.ID,
            CategoryName = x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                            x.Name,
            IsNode = !_context.Categories.Any(xx => xx.ParentId == x.ID),
        }).ToList();
        return new ResultDto<List<ResultGetCategoryForPMSHRDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = AllCategory,
            ListCount = AllCategory.Count
        };
    }
}