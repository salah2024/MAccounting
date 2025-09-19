using Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrand;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.ProductSection.Brand.Queries.GetAllBrand;

public interface IGetAllBrandService
{
    ResultDto<List<ResultGetAllBrandDto>> GetAllBrand(RequestGetAllBrandDto Request,ResultGetTokenDto resultGetTokenDto);
}