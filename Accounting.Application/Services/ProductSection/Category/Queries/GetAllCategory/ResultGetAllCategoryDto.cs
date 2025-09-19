namespace Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategory;

public class ResultGetAllCategoryDto
{
    public Guid Id { get; set; }
    public Guid CategoryMediaId { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsActive { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Code { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string ContentType { get; set; }
    public bool IsNode { get; set; }
}