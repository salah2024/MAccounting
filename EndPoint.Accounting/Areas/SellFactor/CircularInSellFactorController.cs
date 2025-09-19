using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands.InsertPMStockInPMStockGift;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.CheckPMPrizeInPMStock;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetAllPMStockInPMStockGift;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentCircularForSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.SellFactor
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CircularInSellFactorController(ICircularInSellFactorFacad circularInSellFactorFacad) : Controller
    {
        private ICircularInSellFactorFacad _circularInSellFactorFacad = circularInSellFactorFacad;
        
        [HttpPost]
        [Route("GetCurrentPMCircularInSellFactor")]
        public async Task<ActionResult> GetCurrentPMCircularInSellFactor(RequestCurrentPMCircularInSellFactorDto request)
        {
            var Result = await _circularInSellFactorFacad.getCurrentPMCircularInSellFactorService.GetCurrentPMCircularInSellFactor(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("GetCurrentCircularForSellFactor")]
        public async Task<ActionResult> GetCurrentCircularForSellFactor(RequestCurrentCircularForSellFactorDto request)
        {
            var Result = await _circularInSellFactorFacad.getCurrentCircularForSellFactorService.GetCurrentCircularForSellFactor(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("checkPMPrizeInPMStockService")]
        public async Task<ActionResult> checkPMPrizeInPMStockService(RequestCheckPMPrizeInPMStock request)
        {
            var Result = await _circularInSellFactorFacad.checkPMPrizeInPMStockService.CheckPMPrizeInPMStock(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("InsertPMStockInPMStockGift")]
        public ActionResult InsertPMStockInPMStockGift(RequestInsertPMStockInPMStockGiftDto request)
        {
            var Result = _circularInSellFactorFacad.insertPMStockInPMStockGiftService.InsertPMStockInPMStockGift(request);
            return new JsonResult(Result);
        }
        [HttpPost]
        [Route("GetAllPMStockInPMStockGift")]
        public ActionResult GetAllPMStockInPMStockGift(RequestGetAllPMStockInPMStockGiftDto request)
        {
            var Result = _circularInSellFactorFacad.getAllPMStockInPMStockGiftService.GetAllPMStockInPMStockGift(request);
            return new JsonResult(Result);
        }

        [HttpPost]
        [Route("DeletePMStockInPMStockGift")]
        public async Task<ActionResult> DeletePMStockInPMStockGift(RequestDeletePMStockInPMStockGiftDto request)
        {
            var Result = await _circularInSellFactorFacad.deletePMStockInPMStockGiftService.DeletePMStockInPMStockGift(request);
            return new JsonResult(Result);
        }
    }
}