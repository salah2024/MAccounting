using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;

public class CustomerUpdateForSiteAppIraqFrm
{

    public string FirstName { get; set; }
    public List<String> lstSocial { get; set; }
    public List<IFormFile> File { get; set; }
}