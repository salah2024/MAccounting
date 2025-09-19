using Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetProductModelDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.ProductSection.ProductModel.Queries;

public interface IGetProductModelDetailsService
{
    /// <summary>
    /// گرفتن جزییات محصول
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<ResultGetProductModelDetailsDto>> ExecuteAsync(RequestGetProductModelDetailsDto request);
}
