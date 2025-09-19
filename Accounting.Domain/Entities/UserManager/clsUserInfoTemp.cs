using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserInfoTemp")]
public class clsUserInfoTemp: clsBaseEntity
{
    public string? Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string DisplayName { get; set; } = "";
    public DateTime? BirthDate { get; set; }
    public string? Mobile { get; set; } = "";
    public string? NationalCode { get; set; }
    public bool Gender { get; set; } = true;
    public bool IsLoadedImage { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsVerificationCode { get; set; } = true;
    public Guid LanguageId { get; set; }
    public Guid NationalityId { get; set; }
    public string Address { get; set; }
}