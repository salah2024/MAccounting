namespace Accounting.Application.Services.ProductSection.Product.Commands.ActiveDeActiveProduct;

public class ActiveDeActiveProductDto
{
    public Guid ProductId { get; set; }
    public bool ActiveDeActive { get; set; }
}