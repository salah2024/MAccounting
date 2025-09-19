using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PlaceManagement;

[Table("tblCompanyInfo")]
public class clsCompanyInfo:clsBaseEntity
{
    public string RegisterCode { get; set; }
    public string NationalCode { get; set; }
    public string EconomicCode { get; set; }
    [ForeignKey("clsCustomerPlaceInfo")]
    public Guid CustomerPlaceInfoId { get; set; }
    public virtual clsCustomerPlaceInfo CustomerPlaceInfo { get; set; }
}