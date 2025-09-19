namespace Accounting.Application.Services.Store.Menu.Queries.GetMenuWithId;

public class ResultMenuDto
{
    public string MenuName { get; set; }
    public string RelatedTo { get; set; }
    public Guid TypeId { get; set; }
    public string TypeName { get; set; }
    public List<PropertySubPropertyForMenuEditDto> lstPSPForMenuEdit { get; set; }
    public List<PSPForMenuEditDto> lstPSFM { get; set; }
}

public class PropertySubPropertyForMenuEditDto
{
    public Guid PropertyId { get; set; }
    public Guid? SubPropertyId { get; set; }
}