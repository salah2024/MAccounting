using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.Product;

/// <summary>
/// موجودیت واسط بین دسته بندی و محصول و سابقه های این دو
/// محصول تست از تاریخ فلان تا تاریخ فلان این دسته بندی ها را داشته است
/// </summary>
[Table("tblProductsCategories")]
public class clsProductCategory : CustomBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی محصول
    /// </summary>
    public Guid ProductId { get; set; }
    
    /// <summary>
    /// آیدی دسته بندی
    /// </summary>
    public Guid CategoryId { get; set; }

    #endregion

    #region Relations

    public clsProduct Product { get; set; }

    public clsCategory Category { get; set; }

    #endregion
}
