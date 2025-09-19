using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptPayingTypeMixedDocsMedia",Schema = "dbo")]
public class clsStoreHouseReceiptPayingTypeMixedDocsMedia:clsBaseEntity
{
    public string DocName { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal DocNum { get; set; }
    public DateTime DocDate { get; set; }
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("StoreHouseReceiptPayingTypeMixed")]
    public Guid StoreHouseReceiptPayingTypeMixedId { get; set; }
    public clsStoreHouseReceiptPayingTypeMixed StoreHouseReceiptPayingTypeMixed { get; set; }
    public int Order { get; set; }
    //موقع درج  چه ریویو ای در حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که حواله انبار فعال در موقع درج این رکورد کدام بوده است
    public long StoreHouseReceiptReviewNumber { get; set; }
}