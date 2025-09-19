namespace Accounting.Application.Services.ProductSection.Product.Queries.GetAllProductMedia;

public class ResultGetAllProductMediaDto
{
    public Guid ProductMediaId { get; set; }
    public Guid ProductId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
}