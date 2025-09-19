using Accounting.Application.Interface.OtherSection.FacadPattern.Application.SellFactor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ChangeInvoiceDraftToInvoice;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.RemoveInvoiceDraft;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetInvoiceProducts;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetNotPrintedInvoiceDrafts;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.Application.Users.Commands;
using Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Services.Application.Users.Commands.CreateSendDebtSmsLog;
using Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Commands.AddProductModelToIraqInvoiceDraft;
using Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Commands.ChangeIraqInvoiceDraftToInvoice;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.InsertNewProductModelSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.UpdateSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Application.SellFactor;

public class InvoiceDraftFacad(
    IDataBaseContext context,
    IDateTimeService dateTimeService,
    IInsertNewSellFactorTempService insertNewSellFactorTempService,
    IInsertNewProductModelStockSellFactorService insertNewProductModelStockSellFactorService,
    IUpdateSellFactorService updateSellFactorService,
    IHttpContextAccessor httpContextAccessor) : IInvoiceDraftFacad
{
    private IAddProductModelToInvoiceDraftService? _addProductModelToInvoiceDraftService;
    public IAddProductModelToInvoiceDraftService AddProductModelToInvoiceDraftService
        => _addProductModelToInvoiceDraftService ??= new AddProductModelToInvoiceDraftService(context, dateTimeService, httpContextAccessor);

    private IAddProductModelToIraqInvoiceDraftService? _addProductModelToIraqInvoiceDraftService;
    public IAddProductModelToIraqInvoiceDraftService AddProductModelToIraqInvoiceDraftService
        => _addProductModelToIraqInvoiceDraftService ??= new AddProductModelToIraqInvoiceDraftService(context, dateTimeService, httpContextAccessor);

    private IChangeInvoiceDraftToInvoiceService? _changeInvoiceDraftToInvoiceService;
    public IChangeInvoiceDraftToInvoiceService ChangeInvoiceDraftToInvoiceService
        => _changeInvoiceDraftToInvoiceService ??= new ChangeInvoiceDraftToInvoiceService(context, httpContextAccessor, dateTimeService);

    private IChangeIraqInvoiceDraftToInvoiceService? _changeIraqInvoiceDraftToInvoiceService;
    public IChangeIraqInvoiceDraftToInvoiceService ChangeIraqInvoiceDraftToInvoiceService
        => _changeIraqInvoiceDraftToInvoiceService ??= new ChangeIraqInvoiceDraftToInvoiceService(context, httpContextAccessor, insertNewSellFactorTempService, insertNewProductModelStockSellFactorService, updateSellFactorService, dateTimeService);

    private IRemoveInvoiceDraftService? _removeInvoiceDraftService;
    public IRemoveInvoiceDraftService RemoveInvoiceDraftService
        => _removeInvoiceDraftService ??= new RemoveInvoiceDraftService(context, httpContextAccessor);

    private IGetNotPrintedInvoiceDraftsService? _getNotPrintedInvoiceDraftsService;
    public IGetNotPrintedInvoiceDraftsService GetNotPrintedInvoiceDraftsService
        => _getNotPrintedInvoiceDraftsService ??= new GetNotPrintedInvoiceDraftsService(context);

    private IGetInvoiceProductsService? _getInvoiceProductsService;
    public IGetInvoiceProductsService GetInvoiceProductsService
        => _getInvoiceProductsService ??= new GetInvoiceProductsService(context, httpContextAccessor);

    private ICreateSendDebtSmsLogService? _createSendDebtSmsLogService;
    public ICreateSendDebtSmsLogService CreateSendDebtSmsLogService
        => _createSendDebtSmsLogService ??= new CreateSendDebtSmsLogService(context, httpContextAccessor, dateTimeService);
}
