using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Services.Store.User.LoginUser.Commands;

public class ApplicationUser:IdentityUser
{
    public bool IsActive { get; set; }
}