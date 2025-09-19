using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.RoleClaimJWT.Forms;

public class NewRoleClaimJWTFrm
{
    public Guid RoleId { get; set; }

    [MaxLength(1500)]
    public List<string> ClaimValue { get; set; }
}