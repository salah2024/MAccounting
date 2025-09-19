namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ModifyProductStockToMax;

public class RequestModifyProductStockToMaxDto
{
    /// <summary>
    /// درخواست برای تغییر موجودی محصول در پیش فاکتور به حداکثر تعداد آن
    /// </summary>
    public Guid ProductModelId { get; set; }
}