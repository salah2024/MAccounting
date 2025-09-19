using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;
using Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Commands.AddProductModelToIraqInvoiceDraft;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Commands;

public interface IAddProductModelToIraqInvoiceDraftService
{
    /// <summary>
    /// افزودن محصول به پیش فاکتور عراق
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultAddProductModelToIraqInvoiceDraftDto>> ExecuteAsync(RequestAddProductModelToIraqInvoiceDraftDto request);
}