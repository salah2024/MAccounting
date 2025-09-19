namespace Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryMedia;

public class ResultGetAllCategoryMediaDto
{
    public Guid CategoryMediaId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }
}