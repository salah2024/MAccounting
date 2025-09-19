using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Brand.Queries;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Store.Brand.Queries.GetAllBrandForStore;

public class GetAllBrandForStoreService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllBrandForStoreService
{
    private IDataBaseContext _context = context;
    private Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<List<ResultGetAllBrandForStoreDto>> GetAllBrandForStore()
    {
        var Brands = _context.Brands.Select(x => new ResultGetAllBrandForStoreDto()
        {
            Id = x.ID,
            Name = x.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
            Order = x.Order,
            FileName = x.BrandMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
            FilePath = x.BrandMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
        }).OrderBy(x => x.Order).AsEnumerable().ToList();
        return new ResultDto<List<ResultGetAllBrandForStoreDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = Brands,
            ListCount = Brands.Count()
        };
    }
}