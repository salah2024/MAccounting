namespace Accounting.Application.Services.SellFactorSection.SellFactor.Forms;

public class UpdateSellFactorFrm
{
    public Guid SellFactorId { get; set; }
    public DateTime ReceiptDate { get; set; }
    public Guid BuyerId { get; set; }
    public Guid? CustomerPlaceInfoId { get; set; }
    public decimal OffOnSellFactor { get; set; }
    public decimal OffSellFactorOnCircular { get; set; }
    public Guid OffOnSellFactorTypeId { get; set; }
    public Guid OffTypeSellFactorOnCircularId { get; set; }
    public Guid SellFactorPayingTypeId { get; set; }
    public Guid SellFactorTypeId { get; set; }
    /// <summary>
    /// هزینه حمل بر عهده خریدار
    /// </summary>
    public bool IsCarryPriceByOur { get; set; } = false;
    /// <summary>
    /// 1- همراه با کالا سند شود
    /// 2- بصورت جدا سند گردد
    /// </summary>
    /// 
    public Guid? CarryPriceTypeId { get; set; }
    public decimal CarryPrice { get; set; }
    /// <summary>
    /// شماره سند حسابداری
    /// </summary>
    public long DocumentNumber { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public string? Description { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    public Guid? VisitorToSellFactorId { get; set; }
    public AddRequesterAndReceiverToSellFactorUSFDto? AddRequesterAndReceiverToSellFactor { get; set; }
    public List<PayingTypeMixedForSellFactorInsertUSFDto>? LstPayingTypeMixedForSellFactorInsert { get; set; }
    public List<AccountingHeadForSellFactorUSFDto>? lstAccountingHeadForSellFactor { get; set; }
    public List<SellFactorChequePaperUSFDto>? lstSellFactorChequePaper { get; set; }
}