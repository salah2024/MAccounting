using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.StoreHouseReceiptReturn;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;
using Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.OtherSection.FacadPattern.StoreHouseReceipt.StoreHouseReceiptReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.DeleteStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnConfirm;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnReject;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllProductModelInStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.StoreHouseReceipt
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreHouseReceiptReturnController(IStoreHouseReceiptReturnFacad storeHouseReceiptReturnFacad) : ControllerBase
    {
        private IStoreHouseReceiptReturnFacad _storeHouseReceiptReturnFacad = storeHouseReceiptReturnFacad;

        [HttpPost]
        [Route("GetAllStoreHouseReceiptReturn")]
        public ActionResult GetAllStoreHouseReceiptReturn(RequestGetAllStoreHouseReceiptReturnDto request)
        {
            var Result = _storeHouseReceiptReturnFacad.getAllStoreHouseReceiptReturnService.GetAllStoreHouseReceiptReturn(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId")]
        public async Task<ActionResult> GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId(RequestGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdDto request)
        {
            var Result = await _storeHouseReceiptReturnFacad.getAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService.GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetAllProductModelInStoreHouseReceiptReturn")]
        public async Task<ActionResult> GetAllProductModelInStoreHouseReceiptReturn(RequestGetAllProductModelInStoreHouseReceiptReturnDto request)
        {
            var Result = await _storeHouseReceiptReturnFacad.getAllProductModelInStoreHouseReceiptReturnService.GetAllProductModelInStoreHouseReceiptReturn(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetAllPMInsertedInSRWithSRRId")]
        public async Task<ActionResult> GetAllPMInsertedInSRWithSRRId(GetAllPMInsertedInSRWithSRRIdFrm request)
        {
            var Result = await _storeHouseReceiptReturnFacad.getAllPMInsertedInSRWithSRRIdService.GetAllPMInsertedInSRWithSRRId(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("DeleteStoreHouseReceiptReturn")]
        public ActionResult DeleteStoreHouseReceiptReturn(RequestDeleteStoreHouseReceiptReturnDto request)
        {
            var Result = _storeHouseReceiptReturnFacad.deleteStoreHouseReceiptReturnService.DeleteStoreHouseReceiptReturn(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("StoreHouseReceiptReturnConfirm")]
        public ActionResult StoreHouseReceiptReturnConfirm(RequestStoreHouseReceiptReturnConfirmDto request)
        {
            var Result = _storeHouseReceiptReturnFacad.storeHouseReceiptReturnConfirmService.StoreHouseReceiptReturnConfirm(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("StoreHouseReceiptReturnReject")]
        public ActionResult StoreHouseReceiptReturnReject(RequestStoreHouseReceiptReturnRejectDto request)
        {
            var Result = _storeHouseReceiptReturnFacad.storeHouseReceiptReturnRejectService.StoreHouseReceiptReturnReject(request);
            return new JsonResult(Result);
        }

    }
}
