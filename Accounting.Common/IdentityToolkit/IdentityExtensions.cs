using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using Microsoft.AspNetCore.Http;
using Accounting.Common.Generate.Token;

namespace Accounting.Common.IdentityToolkit;

/// <summary>
/// کلاس کمکی اعتبار سنجی ورودی ها
/// </summary>
public static class IdentityExtensions
{
    public static void AddErrorsFromResult(this ModelStateDictionary modelState, IdentityResult result)
    {
        ArgumentNullException.ThrowIfNull(modelState);
        ArgumentNullException.ThrowIfNull(result);

        foreach (var error in result.Errors)
        {
            modelState.AddModelError(string.Empty, error.Description);
        }
    }

    /// <summary>
    /// IdentityResult errors list to string
    /// </summary>
    public static string DumpErrors(this IdentityResult result, bool useHtmlNewLine = false)
    {
        ArgumentNullException.ThrowIfNull(result);

        var results = new StringBuilder();
        if (!result.Succeeded)
        {
            foreach (var errorDescription in result.Errors.Select(x => x.Description).Distinct())
            {
                if (string.IsNullOrWhiteSpace(errorDescription))
                {
                    continue;
                }

                if (!useHtmlNewLine)
                {
                    results.AppendLine(errorDescription);
                }
                else
                {
                    results.Append(errorDescription).AppendLine("<br/>");
                }
            }
        }

        return results.ToString();
    }

    /// <summary>
    /// Get identityResult error descriptions into a list
    /// </summary>
    public static List<string> GetIdentityErrorDescription(this IdentityResult identityResult)
    {
        ArgumentNullException.ThrowIfNull(identityResult);

        var result = new List<string>();
        if (!identityResult.Succeeded)
        {
            foreach (var errorDescription in identityResult.Errors.Select(x => x.Description).Distinct())
            {
                result.Add(errorDescription);
            }
        }

        return result;
    }

    /// <summary>
    /// Finds the first claimType's value of the given ClaimsIdentity.
    /// </summary>
    public static string FindFirstValue(this ClaimsIdentity identity, string claimType)
    {
        return identity?.FindFirst(claimType)?.Value;
    }

    /// <summary>
    /// Finds the first claimType's value of the given IIdentity.
    /// </summary>
    public static string GetUserClaimValue(this IIdentity identity, string claimType)
    {
        var identity1 = identity as ClaimsIdentity;
        return identity1?.FindFirstValue(claimType);
    }

    /// <summary>
    /// Extracts the `ClaimTypes.NameIdentifier`'s value of the given IIdentity.
    /// </summary>
    public static Guid? GetUserId(this IIdentity? identity)
    {
        var userIdValue = identity?.GetUserClaimValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdValue))
        {
            return null;
        }

        if (Guid.TryParse(userIdValue, out var userId))
        {
            return userId;
        }
        return null;
    }

    /// <summary>
    /// گرفتن یوزر آیدی کاربر
    /// این متد فقط در مواقعی استفاده میشود که مطمئن هستیم کاربر لاگین است
    /// </summary>
    /// <param name="httpContext"></param>
    /// <returns></returns>
    public static Guid GetLoggedInUserId(this HttpContext httpContext)
    {
        var token = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var userToken = ApiToken.GetDataFromToken(token);
        return Guid.Parse(userToken.UserId);
    }

    public static bool IsCurrentUserHasManagerRole(this HttpContext httpContext)
    {
        var token = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var userToken = ApiToken.GetDataFromToken(token);
        return userToken.HasManagerRole;
    }

    public static bool IsCurrentUserHasOperatorRole(this HttpContext httpContext)
    {
        var token = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var userToken = ApiToken.GetDataFromToken(token);
        return userToken.HasOperatorRole;
    }

    public static Guid GetUserLanguageIdFromToken(this HttpContext httpContext)
    {
        var token = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var userToken = ApiToken.GetDataFromToken(token);
        return Guid.Parse(userToken.LanguageId);
    }

    public static string GetUserFullNameFromToken(this HttpContext httpContext)
    {
        var token = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        if (token is null)
            return string.Empty;
        var userToken = ApiToken.GetDataFromToken(token);
        return userToken.FullName;
    }

    public static UserTokenDto GetUserToken(this HttpContext httpContent)
    {
        var token = httpContent.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        return ApiToken.DeserializeUserToken(token);
    }
}