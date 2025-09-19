using Accounting.Application.Interface.OtherSection.FacadPattern.Salary;
using Accounting.Application.Services.SalarySection.Personnel.Forms;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Salary;
[Route("api/[controller]")]
[ApiController]
public class PersonnelController : ControllerBase
{
    private IPesonnelFacad _pesonnelFacad;

    public PersonnelController(IPesonnelFacad pesonnelFacad)
    {
        _pesonnelFacad = pesonnelFacad;
    }

    [HttpPost]
    [Route("InsertNewPersonnel")]
    public ActionResult InsertNewPersonnel(InsertPersonnelFrm req)
    {
        var result = _pesonnelFacad.insertPersonnelService.InsertPersonnel(req);
        return new JsonResult(result);

    }

    [HttpPost]
    [Route("GetAllCountryForInsertNewPersonnel")]
    public ActionResult GetAllCountryForInsertNewPersonnel()
    {
        var result = _pesonnelFacad.getAllCountryForPersonnelInsertService.GetAllCountryForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllLanguageForInsertNewPersonnel")]
    public ActionResult GetAllLanguageForInsertNewPersonnel()
    {
        var result = _pesonnelFacad.getAllLanguageForPersonnelInsertService.GetAllLanguageForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllOrganizationalPositionForInsertNewPersonnel")]
    public ActionResult GetAllOrganizationalPositionForInsertNewPersonnel()
    {
        var result = _pesonnelFacad.getAllOrganizationalPositionForPersonnelInsertService
            .GetAllOrganizationalPositionForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllOrganizationLevelForInsertNewPersonnel")]
    public ActionResult GetAllOrganizationLevelForInsertNewPersonnel()
    {
        var result = _pesonnelFacad.getAllOrganizationLevelForPersonnelInsertService
            .GetAllOrganizationLevelForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllJobForInsertNewPersonnel")]
    public ActionResult GetAllJobForInsertNewPersonnel()
    {
        var result = _pesonnelFacad.getAllJobForPersonnelInsertService.GetAllJobForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllTypeOfInfoForInsertNewPersonnel")]
    public ActionResult GetAllTypeOfInfoForInsertNewPersonnel()
    {
        var result = _pesonnelFacad.getAllTypeOfInfoForPersonnelInsertService.GetAllTypeOfInfoForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllWorkplaceStatusForInsertNewPersonnel")]
    public ActionResult GetAllWorkplaceStatusForInsertNewPersonnel()
    {
        var result = _pesonnelFacad.getAllWorkplaceStatusForPersonnelInsertService
            .GetAllWorkplaceStatusForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllTypeOfContractForInsertNewPersonnel")]
    public ActionResult GetAllTypeOfContractForInsertNewPersonnel()
    {
        var result =
            _pesonnelFacad.getAllTypeOfContractForPersonnelInsertService.GetAllTypeOfContractForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllEmployeeStatusForInsertNewPersonnel")]
    public ActionResult GetAllEmployeeStatusForInsertNewPersonnel()
    {
        var result =
            _pesonnelFacad.getAllEmployeeStatusForPersonnelInsertService.GetAllEmployeeStatusForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllTypeOfEmploymentsForInsertNewPersonnel")]
    public ActionResult GetAllTypeOfEmploymentsForInsertNewPersonnel()
    {
        var result =
            _pesonnelFacad.getAllTypeOfEmploymentsForPersonnelInsertService.GetAllTypeOfEmploymentsForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllEducationForInsertNewPersonnel")]
    public ActionResult GetAllEducationForInsertNewPersonnel()
    {
        var result =
            _pesonnelFacad.getAllEducationForPersonnelInsertService.GetAllEducationForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllTypeOfTaxExemptionForInsertNewPersonnel")]
    public ActionResult GetAllTypeOfTaxExemptionForInsertNewPersonnel()
    {
        var result =
            _pesonnelFacad.getAllTypeOfTaxExemptionForPersonnelInsertService
                .GetAllTypeOfTaxExemptionForPersonnelInsert();
        return new JsonResult(result);

    }
    [HttpPost]
    [Route("GetAllTypeOfInsuranceForInsertNewPersonnel")]
    public ActionResult GetAllTypeOfInsuranceForInsertNewPersonnel()
    {
        var result =
            _pesonnelFacad.getAllTypeOfInsuranceForPersonnelInsertService.GetAllTypeOfInsuranceForPersonnelInsert();
        return new JsonResult(result);

    }
}
