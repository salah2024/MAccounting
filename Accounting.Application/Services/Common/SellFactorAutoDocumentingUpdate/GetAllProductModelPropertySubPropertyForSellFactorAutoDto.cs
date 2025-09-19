namespace Accounting.Application.Services.Common.SellFactorAutoDocumentingUpdate;

public class GetAllProductModelPropertySubPropertyForSellFactorAutoDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubPropertyName { get; set; }
}
