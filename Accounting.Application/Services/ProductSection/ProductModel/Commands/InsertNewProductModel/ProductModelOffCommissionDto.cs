namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModel;

public class ProductModelOffCommissionDto
{
    public Guid TypeId { get; set; }
    public decimal Value { get; set; }
    public Guid ValueTypeId { get; set; }
}