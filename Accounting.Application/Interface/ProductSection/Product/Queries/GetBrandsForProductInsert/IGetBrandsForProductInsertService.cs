using Accounting.Application.Services.ProductSection.Product.Queries.GetBrandsForProductInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Queries.GetBrandsForProductInsert;

public interface IGetBrandsForProductInsertService
{
    ResultDto<List<ResultBrandsForProductInsertDto>> GetBrandsForProductInsert();
}