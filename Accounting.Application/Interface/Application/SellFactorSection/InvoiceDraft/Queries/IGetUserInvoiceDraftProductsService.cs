using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;

public interface IGetUserInvoiceDraftProductsService
{
    /// <summary>
    /// گرفتن محصولات داخل سبد خرید کاربر
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<ResultGetUserInvoiceDraftProductsDto>> ExecuteAsync();
}