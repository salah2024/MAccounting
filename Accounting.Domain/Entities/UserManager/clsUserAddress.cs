using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.RouteManagement;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserAddress")]
public class clsUserAddress : clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    [MaxLength(10)]
    [Display(Name = "Postal Code")]
    [Required(ErrorMessage = "The postal code should not be empty")]
    [RegularExpression("([0-9]+)", ErrorMessage = "Please enter valid Number")]
    public string PostalCode { get; set; }
    [ForeignKey("ProvinceCity")]
    public Guid? ProvinceCityId { get; set; }
    public virtual clsProvinceCity? ProvinceCity { get; set; }
    [ForeignKey("Area")]
    public Guid? AreaId { get; set; }
    public virtual clsArea? Area { get; set; }
    [ForeignKey("Route")]
    public Guid? RouteId { get; set; }
    public virtual clsRoute? Route { get; set; }
    public string Address { get; set; }
    [RegularExpression("([0-9]+)", ErrorMessage = "Please enter valid Number")]
    public string PhoneNumber { get; set; }
    public int Order { get; set; }
}