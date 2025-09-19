using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PlaceManagement;
[Table("tblCustomerPlaceInfoOtherCallNumberses")]
public class clsCustomerPlaceInfoOtherCallNumbers : clsBaseEntity
{
    [ForeignKey("CustomerPlaceInfo")]
    public Guid? CustomerPlaceInfoId { get; set; }
    public clsCustomerPlaceInfo CustomerPlaceInfo { get; set; }
    public string Name { get; set; }
    public string Number { get; set; }
    [ForeignKey("Post")]
    public Guid? PostId { get; set; }
    public clsBaseInfo Post { get; set; }
}
