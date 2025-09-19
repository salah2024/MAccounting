using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouseReceipt;

[Table("tblStoreHouseReceiptOtherCurrency")]
public class clsStoreHouseReceiptOtherCurrency:clsBaseEntity
{
    [ForeignKey("storeHouseReceipt")]
    public Guid StoreHouseReceiptId { get; set; }
    public clsStoreHouseReceipt storeHouseReceipt { get; set; }
    [ForeignKey("CurrencyType")]
    public Guid? CurrencyTypeId { get; set; }
    public clsBaseInfo CurrencyType { get; set; }
    //موقع درج،  چه ریویو ای در حواله انبار فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که حواله انبار فعال در موقع درج این رکورد کدام بوده است
    public long StoreHouseReceiptReviewNumber { get; set; }

}