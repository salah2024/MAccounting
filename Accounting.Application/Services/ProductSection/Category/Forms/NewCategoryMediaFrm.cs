using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.Category.Forms;

public class NewCategoryMediaFrm
{
    public Guid CategoryId { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}