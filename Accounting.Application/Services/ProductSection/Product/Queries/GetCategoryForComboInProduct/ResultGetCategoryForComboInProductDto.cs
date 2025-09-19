namespace Accounting.Application.Services.ProductSection.Product.Queries.GetCategoryForComboInProduct;

public class ResultGetCategoryForComboInProductDto
{
    public Guid? ParentId { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public bool IsNode { get; set; }
}