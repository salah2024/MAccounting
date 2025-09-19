using Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetAllBrandTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetAllBrandTranslate;

public interface IGetAllBrandTranslateService
{
    ResultDto<List<ResultGetAllBrandTranslateDto>> GetAllBrandTranslate(RequestGetAllBrandTranslateDto Request);
}