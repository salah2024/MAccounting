using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Application.Services.Permission.Commands.DynamicPermission;

public class UnauthorizedResultDto : StatusCodeResult
{
    private const int DefaultStatusCode = StatusCodes.Status403Forbidden;
    public UnauthorizedResultDto() : base(DefaultStatusCode)
    {

    }
}