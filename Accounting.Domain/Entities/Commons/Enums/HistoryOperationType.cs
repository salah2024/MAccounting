namespace Accounting.Domain.Entities.Commons.Enums;

/// <summary>
/// نوع عملیات در موجودیت های سوابق
/// </summary>
public enum HistoryOperationType : byte
{
    /// <summary>
    /// ایجاد
    /// </summary>
    Create,

    // ویرایش
    Edit,

    // حذف
    Delete,

    // بازیابی
    Restore
}