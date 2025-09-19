using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.PlaceManagement;
[Table("tblCustomerPlaceInfoSocialNumber")]
public class clsCustomerPlaceInfoSocialNumber : clsBaseEntity
{
    [ForeignKey("CustomerPlaceInfo")]
    public Guid CustomerPlaceInfoId { get; set; }
    [ForeignKey("SocialType")]
    public Guid TypeId { get; set; }
    public string Number { get; set; }
    public string Target { get; set; }
    public clsCustomerPlaceInfo CustomerPlaceInfo { get; set; }
    public clsBaseInfo SocialType { get; set; }
}
