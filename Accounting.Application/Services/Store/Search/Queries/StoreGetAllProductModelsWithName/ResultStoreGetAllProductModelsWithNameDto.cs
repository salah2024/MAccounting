namespace Accounting.Application.Services.Store.Search.Queries.StoreGetAllProductModelsWithName;

public class ResultStoreGetAllProductModelsWithNameDto
{
    public string AdditionalCode { get; set; }
    public Guid ProductModelId { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
    public string BrandName { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
}