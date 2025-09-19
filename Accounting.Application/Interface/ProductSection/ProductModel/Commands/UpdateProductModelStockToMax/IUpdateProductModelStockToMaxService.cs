using Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModelStockToMax;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Commands.UpdateProductModelStockToMax;

public interface IUpdateProductModelStockToMaxService
{
    /// <summary>
    /// تغییر موجودی یک محصول در پیش فاکتور به کل ظرفیت آن محصول
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<ResultUpdateProductModelStockToMaxDto>> ExecuteAsync(Guid productModelId);
}