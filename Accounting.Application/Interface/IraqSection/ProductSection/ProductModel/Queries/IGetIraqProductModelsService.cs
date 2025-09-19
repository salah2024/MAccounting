using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;
using Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetIraqProductModels;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.ProductSection.ProductModel.Queries;

public interface IGetIraqProductModelsService
{
    /// <summary>
    /// خواندن مدل محصولات برای عراق
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultGetIraqProductModelsAndOtherDataForPageDto>> ExecuteAsync(RequestGetIraqProductModelsDto request);
}
