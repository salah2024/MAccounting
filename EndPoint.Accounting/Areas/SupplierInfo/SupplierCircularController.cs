using Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierCircular;
using Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierInfo;
using Accounting.Application.Services.OtherSection.FacadPattern.Supplier.SupplierCircular;
using Accounting.Application.Services.OtherSection.FacadPattern.Supplier.SupplierInfo;
using Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrandMedia;
using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrandMedia;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandMediaWithId;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Forms;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;
using Accounting.Application.Services.Supplier.SupplierInfo.Forms;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.SupplierInfo
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierCircularController(ISupplierCircularFacad supplierCircularFacad) : ControllerBase
    {
        private ISupplierCircularFacad _supplierCircularFacad = supplierCircularFacad;

        [HttpPost]
        [Route("InsertSupplierCircular")]
        public ActionResult InsertSupplierCircular(NewSupplierCircularFrm reqFrm)
        {
            var result = _supplierCircularFacad.insertSupplierCircularService.InsertSupplierCircular(reqFrm);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("updateSupplierCircular")]
        public async Task<ActionResult> updateSupplierCircular(UpdateSupplierCircularFrm reqFrm)
        {
            var result = await _supplierCircularFacad.updateSupplierCircularService.UpdateSupplierCircular(reqFrm);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetAllSupplierForSC")]
        public async Task<ActionResult> GetAllSupplierForSC()
        {
            var result = await _supplierCircularFacad.getAllSupplierForSCService.GetAllSupplierForSC();
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetSupplierCircularWithId")]
        public async Task<ActionResult> GetSupplierCircularWithId(RequestGetSupplierCircularWithIdDto request)
        {
            var result = await _supplierCircularFacad.getSupplierCircularWithIdService.GetSupplierCircularWithId(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("DeleteSupplierCircular")]
        public async Task<ActionResult> DeleteSupplierCircular(DeleteSupplierCircularFrm request)
        {
            var result = await _supplierCircularFacad.deleteSupplierCircularService.DeleteSupplierCircular(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("InsertSupplierCircularMedia")]
        public ActionResult InsertSupplierCircularMedia([FromForm] NewSupplierCircularMediaFrm Request)
        {
            ResultDto Result =
                _supplierCircularFacad.insertNewSupplierCircularMediasService.InsertSupplierCircularMedia(Request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("DeleteSupplierCircularMedia")]
        public ActionResult DeleteSupplierCircularMedia(RequestDeleteSupplierCircularDto Request)
        {
            ResultDto Result =
                _supplierCircularFacad.deleteSupplierCircularMediaService.DeleteSupplierCircularMedia(Request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetAllSupplierCircularMedia")]
        public async Task<ActionResult> GetAllSupplierCircularMedia(RequestGetAllSupplierCircularMediaDto Request)
        {
            ResultDto<List<ResultGetAllSupplierCircularMediaDto>> Result = await
                _supplierCircularFacad.getAllSupplierCircularMediaService.GetAllSupplierCircularMedia(Request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetSupplierCircularMediaWithId")]
        public async Task<ActionResult> GetSupplierCircularMediaWithId(RequestSupplierCircularMediaWithIdDto Request)
        {
            ResultDto<ResultSupplierCircularMediaWithIdDto> Result = await _supplierCircularFacad.getSupplierCircularMediaWithIdService.GetSupplierCircularMediaWithId(Request);//$"{id}.txt"; // Here, you should validate the request and the existance of the file.

            if (Result.IsSuccess)
            {
                if (System.IO.File.Exists(Result.Data.FilePath))
                {
                    var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                    return File(fileStream, Result.Data.ContentType);
                }
                else
                {
                    var fileStream1 = System.IO.File.OpenRead("Medias/SupplierCircular/no-image.png");
                    return File(fileStream1, Result.Data.ContentType);
                }
            }
            else
            {
                return new JsonResult(
                    new ResultDto
                    {
                        IsSuccess = false,
                        Message = "file can not returned success",
                    });
            }
        }

        [HttpPost]
        [Route("GetMediaTypeForSupplierCircularMedia")]
        public async Task<ActionResult> GetMediaTypeForSupplierCircularMedia()
        {
            var Result = await
                _supplierCircularFacad.getMediaTypeForSupplierCircularMediaService.GetMediaTypeForSupplierCircularMedia();
            return new JsonResult(Result);
        }
    }
}
