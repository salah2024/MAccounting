using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Domain.Entities.Visitor;

/// <summary>
/// اطلاعات ویزیتور
/// </summary>
[Table("tblVisitors")]
public class clsVisitor : CustomBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی ویزیتور
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// تعداد ویزیت خارج از برنامه
    /// این پراپرتی برای داشتن مقدار پیشفرض در صفحه برنامه روزانه مورد استفاده قرار میگیرد
    /// اگر نال باشد در صفحه ایجاد برنامه روزانه تعداد ویزیت خارج از برنامه را روی نامحدود قرار میدهیم
    /// </summary>
    public int? UnplanVisitCount { get; set; }

    #endregion

    #region Relations

    public clsUserInfo User { get; set; } = null!;

    #endregion
}