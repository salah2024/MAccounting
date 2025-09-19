using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Forms;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilter;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.AutoDocumenting;

[Route("api/[controller]")]
[ApiController]
public class AutoDocumentingController : ControllerBase
{
    private readonly IAutoDocumentingTypeFacad _autoDocumentingTypeFacad;

    public AutoDocumentingController(IAutoDocumentingTypeFacad autoDocumentingTypeFacad)
    {
            _autoDocumentingTypeFacad = autoDocumentingTypeFacad;
        }

    [HttpGet]
    [Route("GetAllAutoDocumentingType")]
    public IActionResult GetAllAutoDocumentingType()
    {
            var Result = _autoDocumentingTypeFacad.getAllAutoDocumentingTypeService.GetAllAutoDocumentingType();
            return new JsonResult(Result);
        }

    [HttpPost]
    [Route("GetAllAccountingHeadForAutoDocCashBox")]
    public IActionResult GetAllAccountingHeadForAutoDocCashBox()
    {
            RequestGetAllAutoDocumentingTypeDto Request = new RequestGetAllAutoDocumentingTypeDto
            {
                TypeName = "AutoDocBox"
            };
            var Result = _autoDocumentingTypeFacad.getAllAccountingHeadForAutoDocByFilterService.GetAllAccountingHeadForAutoDocByFilter(Request);
            return new JsonResult(Result);
        }
        
    [HttpPost]
    [Route("GetAllAccountingHeadForAutoDocBank")]
    public IActionResult GetAllAccountingHeadForAutoDocBank()
    {
            RequestGetAllAutoDocumentingTypeDto Request = new RequestGetAllAutoDocumentingTypeDto
            {
                TypeName = "AutoDocBank"
            };
            var Result = _autoDocumentingTypeFacad.getAllAccountingHeadForAutoDocByFilterService.GetAllAccountingHeadForAutoDocByFilter(Request);
            return new JsonResult(Result);
        }
        
    [HttpPost]
    [Route("GetAllAccountingHeadForAutoDocPay")]
    public IActionResult GetAllAccountingHeadForAutoDocPay()
    {
            RequestGetAllAutoDocumentingTypeDto Request = new RequestGetAllAutoDocumentingTypeDto
            {
                TypeName = "AutoDocPay"
            };
            var Result = _autoDocumentingTypeFacad.getAllAccountingHeadForAutoDocByFilterService.GetAllAccountingHeadForAutoDocByFilter(Request);
            return new JsonResult(Result);
        }
        
        
    [HttpPost]
    [Route("GetAllAccountingHeadForAutoDocIncome")]
    public IActionResult GetAllAccountingHeadForAutoDocIncome()
    {
            RequestGetAllAutoDocumentingTypeDto Request = new RequestGetAllAutoDocumentingTypeDto
            {
                TypeName = "AutoDocIncome"
            };
            var Result = _autoDocumentingTypeFacad.getAllAccountingHeadForAutoDocByFilterService.GetAllAccountingHeadForAutoDocByFilter(Request);
            return new JsonResult(Result);
        }

    [HttpPost]
    [Route("GetAllAccountingHeadForAutoDoc")]
    public IActionResult GetAllAccountingHeadForAutoDoc()
    {
            var Result = _autoDocumentingTypeFacad.getAllAccountingHeadForAutoDocService.GetAllAccountingHeadForAutoDoc();
            return new JsonResult(Result);
        }

    [HttpPost]
    [Route("InsertAutoDoc")]
    public IActionResult InsertAutoDoc(InsertAutoDocFrm Request)
    {
            var Result = _autoDocumentingTypeFacad.insertAutoDocService.InsertAutoDoc(Request);
            return new JsonResult(Result);
        }
        
    [HttpPost]
    [Route("GetAllSellFactorForAutoDoc")]
    public IActionResult GetAllSellFactorForAutoDoc(RequestGetAllSellFactorForAutoDocDto Request)
    {
            var Result = _autoDocumentingTypeFacad.getAllSellFactorForAutoDocService.GetAllSellFactorForAutoDoc(Request);
            return new JsonResult(Result);
        }
        
    [HttpPost]
    [Route("GetLastDocumentNumber")]
    public IActionResult GetLastDocumentNumber()
    {
            var Result = _autoDocumentingTypeFacad.getLastDocumentNumberService.GetLastDocumentNumber();
            return new JsonResult(Result);
        }

    [HttpPost]
    [Route("GetAllUsersWithUserGroupForAutoDoc")]
    public IActionResult GetAllUsersWithUserGroupForAutoDoc()
    {
            var Result = _autoDocumentingTypeFacad.getAllUsersWithUserGroupForAutoDocService.GetAllUsersWithUserGroupForAutoDoc();
            return new JsonResult(Result);
        }
}