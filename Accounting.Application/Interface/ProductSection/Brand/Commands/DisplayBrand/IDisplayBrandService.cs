using Accounting.Application.Services.ProductSection.Brand.Commands.DisplayBrand;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Commands.DisplayBrand;

public interface IDisplayBrandService
{
    ResultDto DisplayBrand(RequestDisplayBrandDto request);
}