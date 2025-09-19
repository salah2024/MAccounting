namespace Accounting.Domain.Entities.AuditableEntity;

/// <summary>
/// این کلاس جهت مقدار دهی خواص سایه ایی مورد استفاده قرار میگیرد
/// </summary>
public class AppShadowProperties
{
    /// <summary>
    /// چرا نال است ؟
    /// چون هنگام
    /// Seed
    /// کردن اطلاعات به یوزر ایجنت دسترسی نداریم
    /// </summary>
    public string? UserAgent { set; get; }

    /// <summary>
    /// چرا نال است ؟
    /// چون هنگام
    /// Seed
    /// کردن اطلاعات به آی پی دسترسی نداریم
    /// </summary>
    public string? UserIp { set; get; }

    /// <summary>
    /// تاریخ الان
    /// </summary>
    public DateTime Now { set; get; }

    /// <summary>
    /// آیدی کاربر
    /// </summary>
    public Guid? UserId { set; get; }
}
