using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PlaceManagement;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Media;

[Table("tblCustomerPlaceMedia")]
public class clsCustomerPlaceMedia : clsBaseEntity
{
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("CustomerPlace")]
    public Guid CustomerPlaceId { get; set; }
    public clsCustomerPlaceInfo CustomerPlace { get; set; }
    public int Order { get; set; }
    
    
}