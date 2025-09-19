namespace Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryWithId;

public class ResultGetCategoryWithIdDto
{
    public string Code { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}