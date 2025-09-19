using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Domain.Entities.SellFactor;

/// <summary>
/// همیشه بایستی یک نرخ تبدیل فعال برای دو ارز داشته باشیم
/// مثلا دلار (فرام کارنسی) به ریال (تو کارنسی) در تاریخ 18/11/1403 ساعت 11، 840000 (نرخ تبدیل) ریال میباشد
/// </summary>
[Table("tblCurrencyConversionRate")]
public class clsCurrencyConversionRate : clsBaseEntity
{
    public CurrencyEnum FromCurrency { get; set; }
    public CurrencyEnum ToCurrency { get; set; }
    public DateTime DateTime { get; set; }
    /// <summary>
    /// نرخ تبدیل
    /// </summary>
    [Column(TypeName = "decimal(30, 12)")]
    public decimal ConversionRate { get; set; }
    public bool IsActive { get; set; }
}
