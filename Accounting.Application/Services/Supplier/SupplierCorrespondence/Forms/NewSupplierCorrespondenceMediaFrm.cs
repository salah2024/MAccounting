using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;

public class NewSupplierCorrespondenceMediaFrm
{
    public Guid SupplierCorrespondenceId { get; set; }
    public Guid MediaType { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}