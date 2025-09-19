namespace Accounting.Application.Services.Store.Menu.Queries.GetMenuWithId;

public class PSPForMenuEditDto
{
    public Guid PropertyId { get; set; }
    public List<Guid?> lstSubPropertyIds { get; set; }
}