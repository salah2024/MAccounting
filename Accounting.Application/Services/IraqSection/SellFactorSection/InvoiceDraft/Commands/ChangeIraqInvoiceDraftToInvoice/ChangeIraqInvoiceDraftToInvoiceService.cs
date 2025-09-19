using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.InsertNewProductModelSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.UpdateSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Forms;
using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;
using Accounting.Application.Services.SellFactorSection.SellFactor.Forms;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Commands.ChangeIraqInvoiceDraftToInvoice;

public class ChangeIraqInvoiceDraftToInvoiceService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IInsertNewSellFactorTempService insertNewSellFactorTempService,
    IInsertNewProductModelStockSellFactorService insertNewProductModelStockSellFactorService,
    IUpdateSellFactorService updateSellFactorService,
    IDateTimeService dateTimeService) : IChangeIraqInvoiceDraftToInvoiceService
{
    public async Task<ResultDto> ExecuteAsync()
    {
        var userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        var result = new ResultDto();
        var invoiceDraft = await context.InvoiceDrafts
            .Where(x => x.UserId == userId)
            .Where(x => x.IsConfirm == false)
            .Where(x => x.Products.Any())
            .Include(x => x.Products)
            .ThenInclude(x => x.ProductModel)
            .ThenInclude(x => x.ProductModelStocks)
            .FirstOrDefaultAsync();

        if (invoiceDraft != null)
        {
            invoiceDraft.IsConfirm = true;
            invoiceDraft.ConfirmDateTime = dateTimeService.GetDateTimeNow();

            await context.SaveChangesAsync();

            var createSellFactor = await insertNewSellFactorTempService.InsertNewSellFactorTemp();
            if (createSellFactor.Data is null)
            {
                throw new Exception("Can't create new sell factor");
            }

            foreach (var product in invoiceDraft.Products)
            {
                await insertNewProductModelStockSellFactorService.InsertNewProductModelStockSellFactor(
                    new InsertNewProductModelSellFactorFrm()
                    {
                        Count = product.Count,
                        Off = 0,
                        OffTypeId = Guid.Parse("12d2efa0-cd74-4296-9bdc-fb700f4f9ce4"), // نوع تخفیف: ارز جاری سیستم
                        ProductModelStockId = product.ProductModel.ProductModelStocks.First().ID,
                        SellFactorId = createSellFactor.Data.SellFactorId,
                        VisitorPoorsant = 0,
                        SellPrice = product.ProductModel.ProductModelStocks.First().MainSellPrice,
                        VisitorPoorsantTypeId = Guid.Parse("12d2efa0-cd74-4296-9bdc-fb700f4f9ce4") // نوع پورسانت: ارز جاری سیستم
                    });
            }

            await updateSellFactorService.ExecuteAsync(new UpdateSellFactorFrm()
            {
                CarryPrice = 0,
                BuyerId = userId,
                IsCarryPriceByOur = false,
                lstAccountingHeadForSellFactor =
                [
                    new()
                    {
                        AccountingHeadId = Guid.Parse("e429a734-59f0-439a-b05e-280bd33affe3"),
                        QuestionSettingId = Guid.Parse("56a4d9e6-d44c-4fd2-9dde-68bbb878edf2"),
                        UserId = userId
                    },

                    new()
                    {
                        AccountingHeadId = Guid.Parse("0353bc07-6778-4460-a444-4db3963bbf34"),
                        QuestionSettingId = Guid.Parse("f5e7a3f3-6474-4cf3-9afc-315b3e149fed")
                    }
                ],
                OffOnSellFactor = 0,
                OffOnSellFactorTypeId = Guid.Parse("12d2efa0-cd74-4296-9bdc-fb700f4f9ce4"), // نوع تخفیف فاکتور: ارز جاری سیستم
                OtherCurrencyTypeId = Guid.Parse("F19E6939-C675-4F24-8911-6E3AD990D635"), // نوع ارز فاکتور: دلار
                ReceiptDate = dateTimeService.GetDateTimeNow(),
                SellFactorId = createSellFactor.Data.SellFactorId,
                SellFactorPayingTypeId = Guid.Parse("32bd380c-82c7-4997-8411-410983d15814"), // نحوه پرداخت: بدهکاری
                SellFactorTypeId = Guid.Parse("e65b2440-ac67-4488-871c-df1cfe77fbf3") // نوع فاکتور: معمولی
            },false);

            // SMS
            //var sumPrice = invoiceDraft.Products.Sum(x => x.Count * x.ProductModel.SellPrice);
            //sumPrice = Math.Truncate(sumPrice!.Value);

            //await KaveNegar.SendFactorSms(notyPhoneNumber, "RegisterFactor", invoiceDraft.Number.ToString(), sumPrice!.Value.ToString(CultureInfo.InvariantCulture));
        }

        result.IsSuccess = true;
        return result;
    }
}