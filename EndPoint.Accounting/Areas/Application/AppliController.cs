using Accounting.Application.Interface.OtherSection.FacadPattern.Application;
using Accounting.Application.Services.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Application;

[Route("api/[controller]")]
[ApiController]
public class AppliController : ControllerBase
{
    private readonly IApplicationFacad _applicationFacad;

    public AppliController(IApplicationFacad applicationFacad)
    {
        _applicationFacad = applicationFacad;
    }
    [HttpPost]
    [Route("GetAllRegisterCustomerWithVisitorIdAndCityId")]
    public ActionResult GetAllRegisterCustomerWithVisitorIdAndCityId(RequestGetAllRegisterCustomerWithVisitorIdAndCityIdDto request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _applicationFacad.getAllRegisterCustomerWithVisitorIdAndCityIdService.GetAllRegisterCustomerWithVisitorIdAndCityId(request);
        return new JsonResult(result);
    }
}