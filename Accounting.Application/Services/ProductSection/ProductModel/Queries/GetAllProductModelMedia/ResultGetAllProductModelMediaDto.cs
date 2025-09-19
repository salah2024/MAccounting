namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModelMedia;

public class ResultGetAllProductModelMediaDto
{
    public Guid ProductModelMediaId { get; set; }
    public Guid ProductModelId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
}