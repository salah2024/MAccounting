namespace Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public class ResultGetProductModelInBascketWithUserIdDto
{
    public Guid Id { get; set; }
    public string AdditionalCode { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public decimal MainSellPrice { get; set; }
    public decimal Off { get; set; }
    public long Count { get; set; }
    public List<ProductModelInBasketPropertySubPropertyIdsDto>? lstPMPSIds { get; set; }
    public List<ProductModelInBasketPropertySubPropertyStringDto>? lstPMPS { get; set; }
}