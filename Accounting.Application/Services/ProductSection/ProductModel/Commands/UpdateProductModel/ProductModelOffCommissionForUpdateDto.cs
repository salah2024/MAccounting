namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModel;

public class ProductModelOffCommissionForUpdateDto
{
    public Guid TypeId { get; set; }
    public long Value { get; set; }
    public Guid ValueTypeId { get; set; }
}