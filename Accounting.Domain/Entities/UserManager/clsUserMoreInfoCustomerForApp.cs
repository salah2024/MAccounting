using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Domain.Entities.UserManager;


[Table("tblUserMoreInfoCustomerForApp")]
public class clsUserMoreInfoCustomerForApp: clsBaseEntity
{
    [ForeignKey(nameof(clsUserInfo))]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public string? KeyWords { get; set; }
    public string? CityRoute { get; set; }
    public int? CustomerPlaceCount { get; set; }
    public string? CustomerPlaceClass { get; set; }
    public string? CustomerPlaceGuild { get; set; }
    public int? CustomerPlaceMaxPersonnelCountInAnyPlaceInfo { get; set; }
    public bool? CustomerPlaceHasAnyPhotoInAnyPlaceInfo { get; set; }
    public bool? CustomerPlaceHasAnyVideoInAnyPlaceInfo { get; set; }
    public string? CustomerSocialMedia { get; set; }
    public double? CustomerMaxOrderSize { get; set; }
    public long? CreationSequence { get; set; }
    public long? UpdateSequence { get; set; }

    public bool? HasTelegram { get; set; }
    public bool? HasWhatsApp { get; set; }

}