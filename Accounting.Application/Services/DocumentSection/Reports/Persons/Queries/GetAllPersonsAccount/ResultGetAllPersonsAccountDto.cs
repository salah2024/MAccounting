using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;

public class ResultGetAllPersonsAccountDto
{
    public List<GetAllPersonsAccountDto> AllPersonsAccount { get; set; }
    public List<ResultGetAllPMInsertedInSFDto> AllPersonsSellFactor { get; set; }
    public List<ResultGetAllProductModelStoreHouseReceiptDto> AllPersonsStorehouseReceiptFactor { get; set; }
    public decimal AllCreditorLastPages { get; set; }
    public decimal AllDebtorLastPages { get; set; }
    public decimal AllCreditorCurrent { get; set; }
    public decimal AllDebtorCurrent { get; set; }
    public decimal DifferenceAmount { get; set; }
    public string Diagnosis { get; set; }
    public string CurrentCurrencyName { get; set; }
}

public class GetAllPersonsAccountDto
{
    public DateTime Date { get; set; }
    public DateTime ReceiptDate { get; set; }
    public Guid AccountingHeadId { get; set; }
    public long Number { get; set; }
    public string AccountHeadCode { get; set; }
    public string AccountHeadName { get; set; }
    public string FullName { get; set; }
    public string? Description { get; set; }
    public string? DetailsDescription { get; set; }
    public decimal Creditor { get; set; }
    public decimal Debtor { get; set; }
    public string? FactorCode { get; set; }
    public Guid? RecordId { get; set; }
    public FactorType? factorType { get; set; }
    public long OrderForReport { get; set; }
    public string DocumentType { get; set; }
}
