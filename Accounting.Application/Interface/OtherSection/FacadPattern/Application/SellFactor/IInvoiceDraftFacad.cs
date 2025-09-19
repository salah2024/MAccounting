using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.Application.Users.Commands;
using Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Commands;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Application.SellFactor;

public interface IInvoiceDraftFacad
{
    IAddProductModelToIraqInvoiceDraftService AddProductModelToIraqInvoiceDraftService { get; }
    IAddProductModelToInvoiceDraftService AddProductModelToInvoiceDraftService { get; }
    IChangeInvoiceDraftToInvoiceService ChangeInvoiceDraftToInvoiceService { get; }
    IChangeIraqInvoiceDraftToInvoiceService ChangeIraqInvoiceDraftToInvoiceService { get; }
    IRemoveInvoiceDraftService RemoveInvoiceDraftService { get; }
    IGetNotPrintedInvoiceDraftsService GetNotPrintedInvoiceDraftsService { get; }
    IGetInvoiceProductsService GetInvoiceProductsService { get; }
    ICreateSendDebtSmsLogService CreateSendDebtSmsLogService { get; }
}