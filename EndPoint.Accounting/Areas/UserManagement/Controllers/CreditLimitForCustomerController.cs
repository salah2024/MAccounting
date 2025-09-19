using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreditLimitForCustomerController : ControllerBase
    {
        private readonly ICreditLimitForCustomerFacad _creditLimitForCustomerFacad;
        public CreditLimitForCustomerController(ICreditLimitForCustomerFacad creditLimitForCustomerFacad)
        {
            _creditLimitForCustomerFacad = creditLimitForCustomerFacad;
        }

        [HttpPost]
        [Route("GetCreditLimitForCustomerActive")]
        public ActionResult GetCreditLimitForCustomerActive(RequestCreditLimitForCustomerActiveDto Request)
        {
            ResultDto<List<ResultCreditLimitForCustomerActiveDto>> Result = _creditLimitForCustomerFacad.getCreditLimitForCustomerActiveService.GetCreditLimitForCustomerActive(Request);
            return new JsonResult(Result);
        }


        [HttpPost]
        [Route("AddNewCreditLimitForCustomer")]
        public ActionResult AddNewCreditLimitForCustomer(CreditLimitForCustomerFrm Request)
        {
            ResultDto Result = _creditLimitForCustomerFacad.insertNewCreditLimitForCustomerService.InsertNewCreditLimitForCustomer(Request);
            return new JsonResult(Result);
        }

    }
}
