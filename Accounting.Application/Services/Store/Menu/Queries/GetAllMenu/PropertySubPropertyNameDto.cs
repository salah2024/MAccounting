namespace Accounting.Application.Services.Store.Menu.Queries.GetAllMenu;

public class PropertySubPropertyNameDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubAttributes { get; set; }
}