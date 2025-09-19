namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelWithId;

public class ResultGetProductModelOffCommissionWithIdDto
{
    public Guid TypeId { get; set; }
    public decimal Value { get; set; }
    public Guid ValueTypeId { get; set; }
}