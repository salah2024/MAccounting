namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;

public class ResultGetAllPropertySubPropertyForProductModelDto
{
    public Guid PropertyId { get; set; }
    public List<GetAllSubPropertyForProductModelDto> lstSubPropertyIds { get; set; }
}