using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;

public interface IAddProductModelToInvoiceDraftService
{
    /// <summary>
    /// افزودن مدل محصول به پیش فاکتور
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultAddProductModelToInvoiceDraftDto>> ExecuteAsync(RequestAddProductModelToInvoiceDraftDto request);
}