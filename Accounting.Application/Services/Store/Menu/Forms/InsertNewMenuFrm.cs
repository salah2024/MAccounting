namespace Accounting.Application.Services.Store.Menu.Forms;

public class InsertNewMenuFrm
{
    public string MenuName { get; set; }
    public string RelatedTo { get; set; }
    public Guid TypeId { get; set; }
    public Guid ParentId { get; set; }
    public List<PropertySubPropertyForInsertMenuDto>? lstPSPForInsertMenu { get; set; }
}