using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetInvoiceProducts;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;

public interface IGetInvoiceProductsService
{
    /// <summary>
    /// گرفتن محصولات یک پیش فاکتور
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<List<ResultGetInvoiceProductsDto>>> ExecuteAsync(RequestGetInvoiceProductsDto request);
}
