using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptPayingTypeMixedChequePaperHistory", Schema = "dbo")]
public class clsStoreHouseReceiptPayingTypeMixedChequePaperHistory:clsBaseEntity
{
    [ForeignKey("StoreHouseReceiptPayingTypeMixedChequePaper")]
    public Guid StoreHouseReceiptPayingTypeMixedChequePaperId { get; set; }
    public clsStoreHouseReceiptPayingTypeMixedChequePaper StoreHouseReceiptPayingTypeMixedChequePaper { get; set; }
    [ForeignKey("ChequePaper")]
    public Guid ChequePaperId { get; set; }
    public clsChequePaper ChequePaper { get; set; }
    [ForeignKey("StoreHouseReceiptPayingTypeMixed")]
    public Guid StorehouseReceiptPayingTypeMixedId { get; set; }
    public clsStoreHouseReceiptPayingTypeMixed StoreHouseReceiptPayingTypeMixed { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }//تاریخ صدور
    public DateTime DueDate { get; set; }//تاریخ سررسید
    public bool IsChequeOfDay { get; set; }
    public long StoreHouseReceiptPayingTypeMixedChequePaperReview { get; set; }
    public long StoreHouseReceiptReviewNumber { get; set; }
}
