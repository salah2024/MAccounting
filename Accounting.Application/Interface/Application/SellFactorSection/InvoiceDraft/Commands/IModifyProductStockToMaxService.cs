using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ModifyProductStockToMax;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;

public interface IModifyProductStockToMaxService
{
    /// <summary>
    /// تغییر موجودی محصول در پیش فاکتور به حداکثر تعداد موجودی آن محصول
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<ResultModifyProductStockToMaxDto>> ExecuteAsync(RequestModifyProductStockToMaxDto request);
}