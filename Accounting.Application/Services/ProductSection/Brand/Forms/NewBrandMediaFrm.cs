using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.Brand.Forms;

public class NewBrandMediaFrm
{
    public Guid BrandId { get; set; }
    public Guid MediaType { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}