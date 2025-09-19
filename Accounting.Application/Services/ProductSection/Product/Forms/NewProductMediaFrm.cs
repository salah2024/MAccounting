using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.Product.Forms;

public class NewProductMediaFrm
{
    public Guid ProductId { get; set; }
    public Guid MediaType { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}