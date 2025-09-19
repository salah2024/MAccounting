namespace Accounting.Application.Interface.ProductSection.ProductModelUnit.Queries.GetUnitsByProductModelId;

public interface IGetUnitsByProductModelIdService
{
    /// <summary>
    /// گرفتن واحد های یک مدل محصول
    /// گرفتن رکورد پیشفرض و بزرگتر از آن
    /// برای مثال واحد های یک مدل محصول به ترتیب
    /// عدد پکیج و کارتن است، حال اگر پکیج، واحد پیشفرض مدل محصول باشد
    /// پکیج و بزگتر از آن یعنی کارتن را برگشت میدهیم
    /// </summary>
    Task<Dictionary<Guid, string>> ExecuteAsync(Guid productModelId);
}