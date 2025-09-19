namespace Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;

public class ResultStoreGetAllProductModelDto
{
    public Guid ProductModelId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public decimal SellPrice { get; set; }
}