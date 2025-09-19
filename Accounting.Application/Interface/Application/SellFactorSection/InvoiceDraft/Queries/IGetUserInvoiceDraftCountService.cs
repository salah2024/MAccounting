using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;

public interface IGetUserInvoiceDraftCountService
{
    /// <summary>
    /// گرفتن تعداد کل آیتم های کاربر در سبد خرید
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<int>> ExecuteAsync();
}