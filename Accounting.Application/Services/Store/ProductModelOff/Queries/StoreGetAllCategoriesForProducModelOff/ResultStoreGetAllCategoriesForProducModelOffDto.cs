namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllCategoriesForProducModelOff;

public class ResultStoreGetAllCategoriesForProducModelOffDto
{
    public Guid? ParentId { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public bool IsNode { get; set; }
}