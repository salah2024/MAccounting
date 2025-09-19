namespace Accounting.Application.Services.Store.Menu.Queries.GetAllMenu;

public class ResultGetAllMenuDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string RelatedTo { get; set; }
    public string TypeName { get; set; }
    public Guid? ParentId { get; set; }
    public int Order { get; set; }
    public bool UseForHeader { get; set; }
    public List<MenuPropertySubPropertiesDto> lstMenuPropertySubProperties { get; set; }
    //public ICollection<MenuPropertySubPropertyForGetAllMenuDto> MenuPropertySubProperties { get; set; }
    public List<PropertySubPropertyNameDto> lstPropertySubPropertyName { get; set; }
}