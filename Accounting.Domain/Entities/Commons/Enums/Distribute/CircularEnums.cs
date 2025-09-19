namespace Accounting.Domain.Entities.Commons.Enums.Distribute;

/// <summary>
/// نوع بخشنامه
/// </summary>
public enum CircularType : byte
{
    /// <summary>
    /// محصول
    /// </summary>
    Product,

    /// <summary>
    /// دسته بندی یا گروه کالا
    /// </summary>
    Category,

    /// <summary>
    /// فاکتور
    /// </summary>
    Factor
}