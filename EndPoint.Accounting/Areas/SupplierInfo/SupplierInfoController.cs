using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Brand;
using Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierInfo;
using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Application.Services.StorehouseSection.Storehouse.Forms.InsertNewStorehouse;
using Accounting.Application.Services.Supplier.SupplierInfo.Commands.DeleteSupplierInfo;
using Accounting.Application.Services.Supplier.SupplierInfo.Forms;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetUserFromOtherCallNumbersForInsert;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.SupplierInfo
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierInfoController(ISupplierInfoFacad supplierInfoFacad) : ControllerBase
    {
        private ISupplierInfoFacad _supplierInfoFacad = supplierInfoFacad;

        [HttpGet]
        [Route("GetPostInPlaceTypeForSupplierTask")]
        public async Task<ActionResult> GetPostInPlaceTypeForSupplierTask()
        {
            var result = await _supplierInfoFacad.getPostInPlaceTypeForSupplierTaskService.GetPostInPlaceTypeForSupplierInfoTask();
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetCustomerPlaceInfoForSupplierTask")]
        public async Task<ActionResult> GetCustomerPlaceInfoForSupplierTask(RequestGetCustomerPlaceInfoForSupplierTaskDto request)
        {
            var result = await _supplierInfoFacad.getCustomerPlaceInfoForSupplierTaskService.GetCustomerPlaceInfoForSupplierTask(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetUserFromOtherCallNumbersForInsert")]
        public async Task<ActionResult> GetUserFromOtherCallNumbersForInsert(RequestGetUserFromOtherCallNumbersForInsertDto request)
        {
            var result = await _supplierInfoFacad.getUserFromOtherCallNumbersForInsertService.GetUserFromOtherCallNumbersForInsert(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetSupplierInfoWithUserInfoIdService")]
        public async Task<ActionResult> GetSupplierInfoWithUserInfoIdService(RequestGetSupplierInfoWithUserInfoIdDto request)
        {
            var result = await _supplierInfoFacad.getSupplierInfoWithUserInfoIdService.GetSupplierInfoWithUserInfoId(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("InsertSupplierInfo")]
        public ActionResult InsertSupplierInfo(NewSupplierInfoFrm reqFrm)
        {
            var result = _supplierInfoFacad.insertSupplierInfoService.InsertSupplierInfo(reqFrm);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("UpdateSupplierInfo")]
        public async Task<ActionResult> UpdateSupplierInfo(UpdateSupplierInfoFrm reqFrm)
        {
            var result = await _supplierInfoFacad.updateSupplierInfoService.UpdateSupplierInfo(reqFrm);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("DeleteSupplierInfo")]
        public async Task<ActionResult> DeleteSupplierInfo(RequestDeleteSupplierInfoDto reqFrm)
        {
            var result = await _supplierInfoFacad.deleteSupplierInfoService.DeleteSupplierInfo(reqFrm);
            return new JsonResult(result);
        }
    }
}
