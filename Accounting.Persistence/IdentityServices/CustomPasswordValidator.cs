using Accounting.Common.Dto.Settings;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Accounting.Persistence.IdentityServices;

/// <summary>
/// Extending the Built-in Password Validation
/// More info: http://www.dntips.ir/post/2579
/// </summary>
public class CustomPasswordValidator : PasswordValidator<clsUserInfo>
{
    private readonly HashSet<string> _passwordsBanList;

    public CustomPasswordValidator(
        IdentityErrorDescriber errors, // How to use CustomIdentityErrorDescriber
        IOptionsSnapshot<SiteSettings> configurationRoot) : base(errors)
    {
        ArgumentNullException.ThrowIfNull(configurationRoot);

        _passwordsBanList =
            new HashSet<string>(configurationRoot.Value.PasswordsBanList, StringComparer.OrdinalIgnoreCase);

        if (_passwordsBanList.Count == 0)
        {
            throw new InvalidOperationException("Please fill the passwords ban list in the appsettings.json file.");
        }
    }

    public override async Task<IdentityResult> ValidateAsync(UserManager<clsUserInfo> manager, clsUserInfo user, string password)
    {
        var errors = new List<IdentityError>();

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add(new IdentityError
            {
                Code = "PasswordIsNotSet",
                Description = "لطفا کلمه‌ی عبور را تکمیل کنید."
            });
            return IdentityResult.Failed(errors.ToArray());
        }

        if (string.IsNullOrWhiteSpace(user?.UserName))
        {
            errors.Add(new IdentityError
            {
                Code = "UserNameIsNotSet",
                Description = "لطفا نام کاربری را تکمیل کنید."
            });
            return IdentityResult.Failed(errors.ToArray());
        }

        // First use the built-in validator
        var result = await base.ValidateAsync(manager, user, password);
        errors = result.Succeeded ? new List<IdentityError>() : result.Errors.ToList();

        if (!IsSafePassword(password))
        {
            errors.Add(new IdentityError
            {
                Code = "PasswordIsNotSafe",
                Description = "کلمه‌ی عبور وارد شده به سادگی قابل حدس زدن است."
            });
            return IdentityResult.Failed(errors.ToArray());
        }

        return errors.Count == 0 ? IdentityResult.Success : IdentityResult.Failed(errors.ToArray());
    }

    private static bool AreAllCharsEqual(string data)
    {
        if (string.IsNullOrWhiteSpace(data))
        {
            return false;
        }

        data = data.ToLowerInvariant();
        var firstElement = data.ElementAt(0);
        var equalCharsLen = data.ToCharArray().Count(x => x == firstElement);
        if (equalCharsLen == data.Length)
        {
            return true;
        }

        return false;
    }

    private bool IsSafePassword(string data)
    {
        if (string.IsNullOrWhiteSpace(data))
        {
            return false;
        }

        if (data.Length < 4)
        {
            return false;
        }

        if (_passwordsBanList.Contains(data.ToLowerInvariant()))
        {
            return false;
        }

        if (AreAllCharsEqual(data))
        {
            return false;
        }

        return true;
    }
}