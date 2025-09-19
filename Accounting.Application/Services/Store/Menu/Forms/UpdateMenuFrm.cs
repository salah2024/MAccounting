namespace Accounting.Application.Services.Store.Menu.Forms;

public class UpdateMenuFrm
{
    public Guid MenuId { get; set; }
    public string MenuName { get; set; }
    public string RelatedTo { get; set; }
    public Guid TypeId { get; set; }
}