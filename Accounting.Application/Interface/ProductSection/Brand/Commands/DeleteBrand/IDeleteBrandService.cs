using Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrand;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Commands.DeleteBrand;

public interface IDeleteBrandService
{
    ResultDto DeleteBrand(RequestDeleteBrandDto request);
}