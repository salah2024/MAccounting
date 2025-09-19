using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.SellFactor;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PlaceManagement;

[Table("tblCustomerPlaceInfo")]
public class clsCustomerPlaceInfo : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// این مغازه برای کدام کاربر است
    /// </summary>
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; } = null!;

    /// <summary>
    /// عنوان فروشگاه
    /// </summary>
    public string Name { get; set; }

    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lang { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lat { get; set; }

    [Column(TypeName = "decimal(8, 2)")]
    public decimal Metrazh { get; set; }

    /// <summary>
    /// جواز کسب دارد یا خیر
    /// </summary>
    public bool HasLicense { get; set; }

    /// <summary>
    /// ملکی یا استیجاری
    /// </summary>
    [ForeignKey("OwnershipType")]
    public Guid OwnershipTypeId { get; set; }
    public clsBaseInfo OwnershipType { get; set; }
    public string Phone { get; set; }

    [MaxLength(10)]
    [Display(Name = "Postal Code")]
    [Required(ErrorMessage = "The postal code should not be empty")]
    public string PostalCode { get; set; }
    [ForeignKey("clsRoute")]
    public Guid RouteId { get; set; }
    public virtual clsRoute Route { get; set; }
    public string Address { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool IsActive { get; set; } = true;
    public bool Confirm { get; set; } = false;
    //public Guid? ConfirmerId { get; set; }
    public DateTime? ConfirmTime { get; set; }

    //public Guid GuildId { get; set; }

    /// <summary>
    /// عمده فروش => True
    /// خرده فروش => False
    /// </summary>
    public bool WholeSaler { get; set; }

    #endregion

    #region Relations

    //public clsGuild Guild { get; set; }

    public virtual clsCompanyInfo CompanyInfo { get; set; }
    public virtual clsCustomerPlaceInfoMoreInfoForApp CustomerPlaceInfoMoreInfoForApp { get; set; }
    public ICollection<clsCustomerPlaceMedia> CustomerPlaceMedias { get; set; }
    public ICollection<clsCustomerPlaceInfoClass> CustomerPlaceInfoClasses { get; set; }
    public ICollection<clsCustomerPlaceInfoGuild> CustomerPlaceInfoGuilds { get; set; }
    public ICollection<clsCustomerPlaceInfoOtherCallNumbers> CustomerPlaceInfoOtherCallNumberses { get; set; }
    public ICollection<clsCustomerPlaceInfoSocialNumber> CustomerPlaceInfoSocialNumber { get; set; }
    public ICollection<clsSellFactor> SellFactors { get; set; }

    public ICollection<clsCustomerPlaceInvoiceDraft> CustomerPlaceInvoiceDrafts { get; set; } =
        new List<clsCustomerPlaceInvoiceDraft>();

    #endregion
}