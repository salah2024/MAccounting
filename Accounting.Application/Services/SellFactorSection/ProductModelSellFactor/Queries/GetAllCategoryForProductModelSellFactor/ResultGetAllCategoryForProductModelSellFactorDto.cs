namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryForProductModelSellFactor;



public class ResultGetAllCategoryForProductModelSellFactorDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsActive { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Code { get; set; }
    public bool IsNode { get; set; }
}