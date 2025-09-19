using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetSellPricesProductModelReceiptWithId;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetSellPricesProductModelReceiptWithId;



public class GetSellPricesProductModelReceiptWithIdService : IGetSellPricesProductModelReceiptWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetSellPricesProductModelReceiptWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    //private bool CheckProductModelPropertySubproperty(List<Guid> lstPMSPropertySubPropertyId, List<Guid> lstRequestPS)
    //{
    //    if (lstPMSPropertySubPropertyId.Count != lstRequestPS.Count)
    //    {
    //        return false;
    //    }
    //    foreach (var PMSPS in lstPMSPropertySubPropertyId)
    //    {
    //        bool blnCheck = false;
    //        foreach (var RequestPS in lstRequestPS)
    //        {
    //            if (PMSPS == RequestPS)
    //            {
    //                blnCheck = true;
    //                break;
    //            }
    //        }
    //        if (!blnCheck)
    //        {
    //            return false;
    //        }
    //    }
    //    return true;
    //}

    public ResultDto<ResultSellPricesProductModelReceiptWithIdDto> GetSellPricesProductModelReceiptWithId(RequestSellPricesProductModelReceiptWithIdDto Request)
    {
        ResultSellPricesProductModelReceiptWithIdDto SellPricesProductModelStock = _context.SellPricesProductModelStocks.Where(x => x.ID == Request.SellPricesProductModelReceiptId)
            .Select(x => new ResultSellPricesProductModelReceiptWithIdDto()
            {
                RangesSellPriceName = x.RangesSellPrice.Name,
                CurrencyTypeId = x.CurrencyTypeId,
                Price = x.Price,
                RangesSellPriceId = x.RangesSellPriceId,
                CountryProvinceCityId = x.CoPrCiId,
                AreaId = x.AreaId,
                RouteId = x.RouteId,
                ParentId = x.RangesSellPrice.Name.ToLower() == "country"
                    ? _context.SellPricesProductModelStocks.Where(xx => xx.ProductModelStockId == x.ProductModelStock.ID
                                                                        //&& xx.ProductDate == x.ProductDate
                                                                        //&& xx.ExpireDate == x.ExpireDate
                                                                        //&& CheckProductModelPropertySubproperty(xx.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                                                                        //   x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList())
                                                                        && xx.RangesSellPrice.Name.ToLower() == "main").FirstOrDefault().ID :
                    x.RangesSellPrice.Name.ToLower() == "province" || x.RangesSellPrice.Name.ToLower() == "city" ? _context.ProvinceCities.Where(xx => xx.ID == x.CoPrCiId).FirstOrDefault().ParentId :
                        x.RangesSellPrice.Name.ToLower() == "area" ? _context.Areas.Where(xx => xx.ID == x.AreaId).FirstOrDefault().ProvinceCityId :
                            x.RangesSellPrice.Name.ToLower() == "route" ? _context.Routes.Where(xx => xx.ID == x.RouteId).FirstOrDefault().AreaId : null,
                ParentName = x.RangesSellPrice.Name.ToLower() == "country" ? null :
                    x.RangesSellPrice.Name.ToLower() == "province" ? "country" :
                    x.RangesSellPrice.Name.ToLower() == "city" ? "province" :
                    x.RangesSellPrice.Name.ToLower() == "area" ? "city" :
                    x.RangesSellPrice.Name.ToLower() == "route" ? "area" : null,
            }).AsQueryable().Select(x => new ResultSellPricesProductModelReceiptWithIdDto()
            {
                RangesSellPriceName = x.RangesSellPriceName,
                CurrencyTypeId = x.CurrencyTypeId,
                Price = x.Price,
                RangesSellPriceId = x.RangesSellPriceId,
                CountryProvinceCityId = x.CountryProvinceCityId,
                AreaId = x.AreaId,
                RouteId = x.RouteId,
                ParentId = x.ParentId,
                ParentName = x.ParentName,
            }).FirstOrDefault();
        string strMessage = "The record found";
        return new ResultDto<ResultSellPricesProductModelReceiptWithIdDto>()
        {
            Data = SellPricesProductModelStock,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}