using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Forms;

public class NewSupplierCircularMediaFrm
{
    public Guid SupplierCircularId { get; set; }
    public Guid MediaType { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}