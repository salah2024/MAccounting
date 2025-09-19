using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetAllBrand;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Generate.Token;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrand;

public class GetAllBrandService : IGetAllBrandService
{
    private IDataBaseContext _context;

    public GetAllBrandService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllBrandDto>> GetAllBrand(RequestGetAllBrandDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        int rowsCount = 0;
        var qurGetAllBrand = _context.Brands.OrderByDescending(x => x.InsertDateTime).Include(z => z.BrandTranslates)
            .Select(x => new ResultGetAllBrandDto()
            {
                Id = x.ID,
                Name = x.BrandTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                x.BrandTranslates.FirstOrDefault(x => x.LanguageId == languageId).Name : x.Name,
                Des = x.Des,
                IsDisplay = x.IsDisplay,
            }).AsQueryable();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllBrandDto> lstAllBrands = new List<ResultGetAllBrandDto>();
        if (qurGetAllBrand != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstAllCategories = lstAllCategories.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter.Length - 1 == 0)
            {
                qurGetAllBrand = qurGetAllBrand.Where(x => x.Name.Contains(strSearchValue) || x.Des.Contains(strSearchValue));
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                            {
                                qurGetAllBrand = qurGetAllBrand.Where(x => x.Name.Contains(strSearchValue));
                                break;
                            }
                        case "description":
                            {
                                qurGetAllBrand = qurGetAllBrand.Where(x => x.Des.Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            lstAllBrands = qurGetAllBrand.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        }
        //var result = qurGetAllBrand.ToList();
        return new ResultDto<List<ResultGetAllBrandDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = lstAllBrands,
            ListCount = rowsCount
        };
    }
}