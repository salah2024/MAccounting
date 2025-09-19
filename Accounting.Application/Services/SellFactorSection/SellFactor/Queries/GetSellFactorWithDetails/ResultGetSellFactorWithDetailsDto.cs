namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithDetails;

public class ResultGetSellFactorWithDetailsDto
{
    public string Code { get; set; }
    public DateTime ReceiptDate { get; set; }
    public Guid? BuyerId { get; set; }
    public decimal OffOnSellFactor { get; set; }
    public decimal OffOnSellFactorInBaseCurrency { get; set; }
    public Guid OffOnSellFactorTypeId { get; set; }
    public string OffOnSellFactorTypeLabel { get; set; }
    public Guid SellFactorPayingTypeId { get; set; }
    public Guid SellFactorTypeId { get; set; }
    public string SellFactorTypeName { get; set; }
    public Guid? CarryPriceTypeId { get; set; }
    public decimal CarryPrice { get; set; }
    public decimal? CarryPriceInBaseCurrency { get; set; }
    public bool IsCarryPriceByOur { get; set; }
    public bool? Confirm { get; set; }
    public long? DocumentNumber { get; set; }
    public string? Description { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public string? OtherCurrencyTypeName { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    public Guid? VisitorToSellFactorId { get; set; }
    public Guid? UserRequesterId { get; set; }
    public Guid? UserReceiverId { get; set; }
    public List<PayingTypeMixedForGetSellFactorWithDetailsDto>? LstPayingTypeMixedForSellFactorInsert { get; set; }
    public List<AccountingHeadForGetSellFactorWithDetailsDto>? lstAccountingHeadForSellFactor { get; set; }
    public List<ChequePaperForGetSellFactorWithDetailsDto>? lstSellFactorChequePaper { get; set; }
}