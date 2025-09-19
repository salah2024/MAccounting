using Accounting.Application.Services.ProductSection.BrandTranslate.Commands.DeleteBrandTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.DeleteBrandTranslate;

public interface IDeleteBrandTranslateService
{
    ResultDto DeleteBrandTranslate(RequestDeleteBrandTranslateDto request);
}