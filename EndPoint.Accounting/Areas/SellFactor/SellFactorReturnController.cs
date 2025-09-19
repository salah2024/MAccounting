using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Application.Services.SellFactorSection.SellFactor.Forms;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.SellFactor
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SellFactorReturnController(ISellFactorReturnFacad sellFactorReturnFacad) : ControllerBase
    {
        private ISellFactorReturnFacad _sellFactorReturnFacad = sellFactorReturnFacad;

        [HttpPost]
        [Route("GetAllSellFactorReturn")]
        public ActionResult GetAllSellFactorReturn(RequestGetAllSellFactorReturnDto request)
        {
            var Result = _sellFactorReturnFacad.getAllSellFactorReturnService.GetAllSellFactorReturn(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetAllSellFactorReturnWithSellFactorId")]
        public async Task<ActionResult> GetAllSellFactorReturnWithSellFactorId(RequestGetAllSellFactorReturnWithSellFactorIdDto request)
        {
            var Result = await _sellFactorReturnFacad.getAllSellFactorReturnWithSellFactorIdService.GetAllSellFactorReturnWithSellFactorId(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetAllProductModelInSellFactorReturn")]
        public async Task<ActionResult> GetAllProductModelInSellFactorReturn(RequestGetAllProductModelInSellFactorReturnDto request)
        {
            var Result = await _sellFactorReturnFacad.getAllProductModelInSellFactorReturnService.GetAllProductModelInSellFactorReturn(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetAllPMInsertedInSFForSellFactorReturnWithSFRId")]
        public async Task<ActionResult> GetAllPMInsertedInSFForSellFactorReturnWithSFRId(GetAllPMInsertedInSFWithSFRIdFrm request)
        {
            var Result = await _sellFactorReturnFacad.getAllPMInsertedInSFWithSFRIdService.GetAllPMInsertedInSFWithSFRId(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("SellFactorReturnConfirm")]
        public ActionResult SellFactorReturnConfirm(RequestSellFactorReturnConfirmDto request)
        {
            var Result = _sellFactorReturnFacad.sellFactorReturnConfirmService.SellFactorReturnConfirm(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("SellFactorReturnReject")]
        public ActionResult SellFactorReturnReject(RequestSellFactorReturnRejectDto request)
        {
            var Result = _sellFactorReturnFacad.sellFactorReturnRejectService.SellFactorReturnReject(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("DeleteSellFactorReturn")]
        public ActionResult DeleteSellFactorReturn(RequestDeleteSellFactorReturnDto request)
        {
            var Result = _sellFactorReturnFacad.deleteSellFactorReturnService.DeleteSellFactorReturn(request);
            return new JsonResult(Result);
        }
    }
}
