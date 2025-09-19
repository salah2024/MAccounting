using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.Product.Forms;

public class NewProductModelMediaFrm
{
    public Guid ProductModelId { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}