using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.UpdateStoreHouseReceipt;
using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;

public class UpdateStoreHouseReceiptFrm
{
    public string Code { get; set; }
    public Guid StoreHouseReceiptId { get; set; }
    public DateTime StoreHouseReceiptDate { get; set; }
    public string SupplierFactorCode { get; set; }
    public DateTime ReceiptDate { get; set; }
    public Guid StoreHouseReceiptTypeId { get; set; }
    public Guid UserInfoId { get; set; }
    public decimal OffOnStoreHouseReceipt { get; set; }
    public Guid OffOnStoreHouseReceiptTypeId { get; set; }
    /// <summary>
    /// هزینه حمل بر عهده خریدار
    /// </summary>
    public bool? IsCarryPriceByOur { get; set; }
    /// <summary>
    /// 1- همراه با کالا سند شود
    /// 2- بصورت جدا سند گردد
    /// </summary>
    /// 
    public Guid? CarryPriceTypeId { get; set; }
    public decimal CarryPrice { get; set; }
    public Guid StoreHouseReceiptPayingTypeId { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    /// <summary>
    /// شماره سند حسابداری
    /// </summary>
    public long? DocumentNumber { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public string? Description { get; set; }
    public List<StorehouseReceiptDocsForUpdateDto>? lstSHRDocs { get; set; }
    public List<PayingTypeMixedForUpdateDto>? lstPayingTypeMix { get; set; }
    public List<AccountingHeadForStoreHouseReceiptForUpdateDto>? lstAccountingHeadForStoreHouseReceipt { get; set; }
    public List<StoreHouseReceiptChequePaperDto>? lstStoreHouseReceiptChequePaper { get; set; }
}