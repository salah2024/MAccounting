namespace Accounting.Application.Services.ProductSection.Brand.Commands.DisplayBrand;

public class RequestDisplayBrandDto
{
    public Guid BrandId { get; set; }
    public bool Display { get; set; }
}