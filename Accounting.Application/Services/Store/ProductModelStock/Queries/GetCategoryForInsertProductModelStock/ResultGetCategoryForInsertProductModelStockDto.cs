namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetCategoryForInsertProductModelStock;

public class ResultGetCategoryForInsertProductModelStockDto
{
    public Guid? ParentId { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public bool IsNode { get; set; }
}