using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Identity;

[Table("tblUserToken")]
public class clsUserToken:clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    [MaxLength(6)]
    public string? TokenNumber { get; set; }
    public string? SMSProvider { get; set; }
    public string SMSId { get; set; }
    public enum purpose
    {
        Register,
        ForGotPassword,
        ConfirmedMobile,
        ConfirmedEmail,
        Login
    }
    public purpose SendPurpose { get; set; }
}