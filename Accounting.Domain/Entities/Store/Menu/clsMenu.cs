using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.Menu;

[Table("tblMenu")]
public class clsMenu:clsBaseEntity
{
    public string MenuName { get; set; }
    public string RelatedTo { get; set; }
    /// <summary>
    /// 1-Category
    /// 2-Product
    /// 3-PageForAdv
    /// 4-Nothing
    /// </summary>
    [ForeignKey("BaseInfoType")]
    public Guid TypeId { get; set; }
    public clsBaseInfo BaseInfoType { get; set; }
    [ForeignKey("Menu")]
    public Guid? ParentId { get; set; }
    public clsMenu? Menu { get; set; }
    public int Order { get; set; }
    public bool UseForHeader { get; set; }
    public virtual ICollection<clsMenu> Menus { get; set; }
    public virtual ICollection<clsMenuPropertySubProperty> MenuPropertySubProperties { get; set; }
    public ICollection<clsMenuTranslate> MenuTranslates { get; set; }
}