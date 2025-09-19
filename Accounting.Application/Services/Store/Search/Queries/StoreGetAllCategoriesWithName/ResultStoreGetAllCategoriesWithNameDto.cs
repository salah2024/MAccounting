namespace Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;

public class ResultStoreGetAllCategoriesWithNameDto
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string ParentName { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
}