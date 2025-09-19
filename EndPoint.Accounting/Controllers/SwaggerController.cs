using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Controllers;

[Route("api/[controller]")]
[ApiController]
[Route("swagger")]
[Authorize]
public class SwaggerController : ControllerBase
{

}