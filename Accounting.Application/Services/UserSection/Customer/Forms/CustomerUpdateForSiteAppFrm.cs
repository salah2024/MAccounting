using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.Customer.Forms;

public class CustomerUpdateForSiteAppFrm
{

    public string FirstName { get; set; }
    public List<String> lstSocial { get; set; }
    public List<IFormFile> File { get; set; }
}