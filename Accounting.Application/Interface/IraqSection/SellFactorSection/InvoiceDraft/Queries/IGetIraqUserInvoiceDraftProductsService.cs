using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;
using Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Queries.GetIraqUserInvoiceDraftProducts;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Queries;

public interface IGetIraqUserInvoiceDraftProductsService
{
    /// <summary>
    /// گرفتن محصولات داخل سبد خرید کاربر
    /// عراق
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<ResultGetIraqUserInvoiceDraftProductsDto>> ExecuteAsync(RequestGetIraqUserInvoiceDraftProductsDto request);
}
