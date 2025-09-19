using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;

public class InsertNewStoreHouseReceiptFrm
{
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public string Code { get; set; }
    public DateTime StoreHouseReceiptDate { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public string SupplierFactorCode { get; set; }
    public DateTime ReceiptDate { get; set; }
    public Guid StoreHouseReceiptTypeId { get; set; }
    public Guid UserInfoId { get; set; }
    public decimal OffOnStoreHouseReceipt { get; set; }
    public Guid OffOnStoreHouseReceiptTypeId { get; set; }
    public Guid? CarryPriceTypeId { get; set; }
    public decimal CarryPrice { get; set; }
    public Guid StoreHouseReceiptPayingTypeId { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    public Guid StorehouseId { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public long DocumentNumber { get; set; }
    public List<StoreHouseReceiptChequePaperDto>? lstStoreHouseReceiptChequePaper { get; set; }
    public List<StorehouseReceiptDocsDto>? lstSHRDocs { get; set; }
    public List<PayingTypeMixedDto>? lstPayingTypeMix { get; set; }
    public List<AccountingHeadForStoreHouseReceiptDto>? lstAccountingHeadForStoreHouseReceipt { get; set; }
}