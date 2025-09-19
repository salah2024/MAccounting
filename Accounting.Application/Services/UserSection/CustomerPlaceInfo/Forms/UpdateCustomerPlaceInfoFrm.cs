using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;

namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Forms;

public class UpdateCustomerPlaceInfoFrm
{
    public Guid CustomerPlaceInfoId { get; set; }
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public string Phone { get; set; }
    public string PostalCode { get; set; }
    public Guid RouteId { get; set; }
    public string Address { get; set; }
    public decimal Metrazh { get; set; }
    public bool HasLicense { get; set; }
    public Guid OwnershipTypeId { get; set; }
    //public Guid GuildId { get; set; }
    public RequestCompanyInfoInPlaceForUpdateDto CompanyInfo { get; set; }
}