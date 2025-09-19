using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblSellFactorChequePaperHistory")]
public class clsSellFactorChequePaperHistory:clsBaseEntity
{
    [ForeignKey("SellFactorChequePaper")]
    public Guid SellFactorChequePaperId { get; set; }
    public clsSellFactorChequePaper SellFactorChequePaper { get; set; }

    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }
    public string BackNumber { get; set; }
    public string SerialNumber { get; set; }
    [ForeignKey("UserInfo")]
    public Guid UserId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public string OwnerCheque { get; set; }
    [ForeignKey("Bank")]
    public Guid BankId { get; set; }
    public clsBank Bank { get; set; }
    public string BranchName { get; set; }
    public string AccountNum { get; set; }




    [Column(TypeName = "decimal(18, 3)")]
    public decimal Value { get; set; }


    /// <summary>
    /// در صورتی که برای فاکتور ارزی غیر از ارز جاری سیستم تعیین گردد، طبق جدول نرخ تبدیل، 
    /// مبلغ را حساب نموده و بر مبنای ارز جاری سیستم در این فیلد درج مینماییم
    /// </summary>
    [Column(TypeName = "decimal(24, 12)")]
    public decimal ValueInBaseCurrency { get; set; }



    public DateTime IssuanceDate { get; set; }//تاریخ صدور
    public DateTime DueDate { get; set; }//تاریخ سررسید
    public string? Description { get; set; }
     public long review { get; set; }
   //موقع درج،  چه ریویو ای در فاکتور فروش فعال بوده است
    //بعدا برای تاریخچه مورد نیاز است
    //توسط این فیلد مشخص میشود که فاکتور فروش فعال در موقع درج این رکورد کدام بوده است
    public long SellFactorReviewNumber { get; set; }
}
