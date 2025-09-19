using Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierCircular;
using Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierCorrespondence;
using Accounting.Application.Services.OtherSection.FacadPattern.Supplier.SupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Forms;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondenceMedia;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetSupplierCorrespondenceMediaWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.SupplierInfo
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierCorrespondenceController(ISupplierCorrespondenceFacad supplierCorrespondenceFacad) : ControllerBase
    {
        private ISupplierCorrespondenceFacad _supplierCorrespondenceFacad = supplierCorrespondenceFacad;

        [HttpPost]
        [Route("GetAllSupplierForInsertSC")]
        public async Task<ActionResult> GetAllSupplierForInsertSC()
        {
            var result = await _supplierCorrespondenceFacad.getAllSupplierForInsertSCService.GetAllSupplierForInsertSC();
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("InsertNewSupplierCorrespondence")]
        public ActionResult InsertNewSupplierCorrespondence(NewSupplierCorrespondenceFrm request)
        {
            var result = _supplierCorrespondenceFacad.insertNewSupplierCorrespondenceService.InsertNewSupplierCorrespondence(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetAllUsersInSupplierForInsertSC")]
        public async Task<ActionResult> GetAllUsersInSupplierForInsertSC(RequestGetAllUsersInSupplierForInsertSCFrm request)
        {
            var result = await _supplierCorrespondenceFacad.getAllUsersInSupplierForInsertSCService.GetAllUsersInSupplierForInsertSC(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetAllSupplierCorrespondence")]
        public async Task<ActionResult> GetAllSupplierCorrespondence(RequestGetAllSupplierCorrespondenceFrm request)
        {
            var result = await _supplierCorrespondenceFacad.getAllSupplierCorrespondenceService.GetAllSupplierCorrespondence(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("DeleteSupplierCorrespondence")]
        public async Task<ActionResult> DeleteSupplierCorrespondence(DeleteSupplierCorrespondenceFrm request)
        {
            var result = await _supplierCorrespondenceFacad.deleteSupplierCorrespondenceService.DeleteSupplierCorrespondence(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("UpdateSupplierCorrespondence")]
        public async Task<ActionResult> UpdateSupplierCorrespondence(UpdateSupplierCorrespondenceFrm request)
        {
            var result = await _supplierCorrespondenceFacad.updateSupplierCorrespondenceService.UpdateSupplierCorrespondence(request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("InsertSupplierCorrespondenceMedia")]
        public ActionResult InsertSupplierCorrespondenceMedia([FromForm] NewSupplierCorrespondenceMediaFrm Request)
        {
            ResultDto Result =
                _supplierCorrespondenceFacad.insertNewSupplierCorrespondenceMediasService.InsertSupplierCorrespondenceMedia(Request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("DeleteSupplierCorrespondenceMedia")]
        public ActionResult DeleteSupplierCorrespondenceMedia(RequestDeleteSupplierCorrespondenceDto Request)
        {
            ResultDto Result =
                _supplierCorrespondenceFacad.deleteSupplierCorrespondenceMediaService.DeleteSupplierCorrespondenceMedia(Request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetAllSupplierCorrespondenceMedia")]
        public async Task<ActionResult> GetAllSupplierCorrespondenceMedia(RequestGetAllSupplierCorrespondenceMediaDto Request)
        {
            ResultDto<List<ResultGetAllSupplierCorrespondenceMediaDto>> Result = await
                _supplierCorrespondenceFacad.getAllSupplierCorrespondenceMediaService.GetAllSupplierCorrespondenceMedia(Request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetSupplierCorrespondenceMediaWithId")]
        public async Task<ActionResult> GetSupplierCorrespondenceMediaWithId(RequestSupplierCorrespondenceMediaWithIdDto Request)
        {
            ResultDto<ResultSupplierCorrespondenceMediaWithIdDto> Result = await _supplierCorrespondenceFacad.getSupplierCorrespondenceMediaWithIdService.GetSupplierCorrespondenceMediaWithId(Request);//$"{id}.txt"; // Here, you should validate the request and the existance of the file.

            if (Result.IsSuccess)
            {
                if (System.IO.File.Exists(Result.Data.FilePath))
                {
                    var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                    return File(fileStream, Result.Data.ContentType);
                }
                else
                {
                    var fileStream1 = System.IO.File.OpenRead("Medias/SupplierCorrespondence/no-image.png");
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
        [Route("GetMediaTypeForSupplierCorrespondenceMedia")]
        public async Task<ActionResult> GetMediaTypeForSupplierCorrespondenceMedia()
        {
            var Result = await
                _supplierCorrespondenceFacad.getMediaTypeForSupplierCorrespondenceMediaService.GetMediaTypeForSupplierCorrespondenceMedia();
            return new JsonResult(Result);
        }

    }
}
