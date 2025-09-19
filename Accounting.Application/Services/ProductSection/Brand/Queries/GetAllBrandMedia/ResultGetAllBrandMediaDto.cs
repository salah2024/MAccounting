namespace Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrandMedia;

public class ResultGetAllBrandMediaDto
{
    public Guid BrandMediaId { get; set; }
    public Guid BrandId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }

}