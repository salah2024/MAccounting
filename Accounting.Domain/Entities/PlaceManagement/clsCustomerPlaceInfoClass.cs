using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PlaceManagement;

[Table("tblCustomerPlaceInfoClass")]
public class clsCustomerPlaceInfoClass:clsBaseEntity
{
    #region Properties
    [ForeignKey("CustomerPlaceInfo")]
    public Guid CustomerPlaceInfoId { get; set; }
    [ForeignKey("Class")]
    public Guid ClassId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool IsActive { get; set; }
    #endregion
    #region Relations
    public virtual clsCustomerPlaceInfo CustomerPlaceInfo { get; set; }
    public virtual clsBaseInfo Class { get; set; }
    #endregion
}
