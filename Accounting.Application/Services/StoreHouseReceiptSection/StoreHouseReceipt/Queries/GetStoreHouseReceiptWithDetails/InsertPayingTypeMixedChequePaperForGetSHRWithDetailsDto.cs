using Accounting.Domain.Entities.BankAndCheque;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;

public class InsertPayingTypeMixedChequePaperForGetSHRWithDetailsDto
{
    public clsChequePaper? ChequePaper { get; set; }
    public decimal Value { get; set; }
    public decimal ValueInBaseCurrency { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsChequeOfDay { get; set; }
}