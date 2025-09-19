using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetAllSellPricesProductModelReceipt;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.StoreHouseReceipt;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetAllSellPricesProductModelReceipt;



public class GetAllSellPricesProductModelReceiptService : IGetAllSellPricesProductModelReceiptService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllSellPricesProductModelReceiptService(IDataBaseContext context, IAppLogService appLogService)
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

    private bool IsNode(RequestGetAllSellPricesProductModelReceiptDto Request, clsProductModelStock ProductModelStock, Guid? ObjId)
    {
        var lstSellPricesProductModel = _context.SellPricesProductModelStocks.Where(x => x.ProductModelStockId == ProductModelStock.ID
                //&& x.ProductDate == Request.ProductDate && x.ExpireDate == Request.ExpireDate &&
                //CheckProductModelPropertySubproperty(x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(), Request.lstPropertySubProperties)
            )
            .Select(p => new GetAllParentSellPricesProductModelReceiptDto()
            {
                ParentId = p.RangesSellPrice.Name.ToLower() == "country"
                    ? _context.SellPricesProductModelStocks.Where(x => x.ProductModelStockId == ProductModelStock.ID
                                                                       //&& x.ProductDate == Request.ProductDate && x.ExpireDate == Request.ExpireDate
                                                                       && x.IsActive == true
                                                                       //&&
                                                                       //CheckProductModelPropertySubproperty(x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(), Request.lstPropertySubProperties)
                                                                       && x.RangesSellPrice.Name.ToLower() == "main").FirstOrDefault().ID :
                    p.RangesSellPrice.Name.ToLower() == "province" || p.RangesSellPrice.Name.ToLower() == "city" ? _context.ProvinceCities.Where(x => x.ID == p.CoPrCiId).FirstOrDefault().ParentId :
                        p.RangesSellPrice.Name.ToLower() == "area" ? _context.Areas.Where(x => x.ID == p.AreaId).FirstOrDefault().ProvinceCityId :
                            p.RangesSellPrice.Name.ToLower() == "route" ? _context.Routes.Where(x => x.ID == p.RouteId).FirstOrDefault().AreaId : null
            }).ToList();

        bool blnCheck = true;
        foreach (var item in lstSellPricesProductModel)
        {
            if (ObjId == item.ParentId)
            {
                blnCheck = false;
                break;
            }
        }
        return blnCheck;
    }

    public ResultDto<List<ResultGetAllSellPricesProductModelReceiptDto>> GetAllSellPricesProductModelReceipt(RequestGetAllSellPricesProductModelReceiptDto Request)
    {
        clsProductModelStoreHouseReceipt productModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts.FirstOrDefault(x => x.ID == Request.ProductModelStoreHouseReceiptId);
        if (productModelStoreHouseReceipt == null)
        {
            return new ResultDto<List<ResultGetAllSellPricesProductModelReceiptDto>>()
            {
                Data = new List<ResultGetAllSellPricesProductModelReceiptDto>(),
                IsSuccess = false,
                Message = "the record not found",
                ListCount = 0
            };
        }

        List<Guid> lstProductModelStoreHouseReceiptPropertySubProperty =
            _context.ProductModelStoreHouseReceiptPropertySubProperties.Where(z => z.ProductModelStoreHouseReceiptId == Request.ProductModelStoreHouseReceiptId).Select(x => x.PropertySubPropertyId).ToList();

        List<clsProductModelStock> lstproductModelStock = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties)
            .Where(x => x.ProductModelId == productModelStoreHouseReceipt.ProductModelId
                        && x.ProductDate == productModelStoreHouseReceipt.ProductionDate
                        && x.ExpireDate == productModelStoreHouseReceipt.ExpireDate
                        && x.StorehouseId == productModelStoreHouseReceipt.StorehouseId
                //&& CheckProductModelPropertySubproperty(x.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                //   Request.lstPropertySubProperties)
            ).ToList();
        clsProductModelStock productModelStock = null;
        if (lstproductModelStock.Count != 0)
        {
            foreach (var item in lstproductModelStock)
            {
                if (CheckPropertySubProperty.CheckProductModelPropertySubproperty(item.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                        lstProductModelStoreHouseReceiptPropertySubProperty))
                {
                    productModelStock = item;
                    break;
                }
            }
        }
        if (productModelStock == null)
        {
            return new ResultDto<List<ResultGetAllSellPricesProductModelReceiptDto>>()
            {
                Data = new List<ResultGetAllSellPricesProductModelReceiptDto>(),
                IsSuccess = false,
                Message = "no record added yet",
                ListCount = 0
            };
        }

        var lstSellPricesProductModel = _context.SellPricesProductModelStocks.Where(x => x.ProductModelStockId == productModelStock.ID
                    //&& x.ProductDate == Request.ProductDate && x.ExpireDate == Request.ExpireDate
                    && x.IsActive == true
                //&&
                //CheckProductModelPropertySubproperty(x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(), Request.lstPropertySubProperties)
            )
            .Select(p => new ResultGetAllSellPricesProductModelReceiptDto()
            {
                Id = p.ID,
                ObjId = p.RangesSellPrice.Name.ToLower() == "country" || p.RangesSellPrice.Name.ToLower() == "province"
                                                                      || p.RangesSellPrice.Name.ToLower() == "city" ? _context.ProvinceCities.Where(x => x.ID == p.CoPrCiId).FirstOrDefault().ID :
                    p.RangesSellPrice.Name.ToLower() == "area" ? _context.Areas.Where(x => x.ID == p.AreaId).FirstOrDefault().ID :
                    p.RangesSellPrice.Name.ToLower() == "route" ? _context.Routes.Where(x => x.ID == p.RouteId).FirstOrDefault().ID : null,
                Price = p.Price,
                CurrencyTypeName = p.CurrencyType.Name,
                RangesSellPriceName = p.RangesSellPrice.Name,
                Order = p.RangesSellPrice.Order,
                Name = p.RangesSellPrice.Name.ToLower() == "country" || p.RangesSellPrice.Name.ToLower() == "province"
                                                                     || p.RangesSellPrice.Name.ToLower() == "city"
                    ? _context.ProvinceCities.Where(x => x.ID == p.CoPrCiId).FirstOrDefault().Name : p.RangesSellPrice.Name.ToLower() == "area" ? _context.Areas.Where(x => x.ID == p.AreaId).FirstOrDefault().Name
                        : p.RangesSellPrice.Name.ToLower() == "route" ? _context.Routes.Where(x => x.ID == p.RouteId).FirstOrDefault().Name : "Main",
                ParentId = p.RangesSellPrice.Name.ToLower() == "country"
                    ? _context.SellPricesProductModelStocks.Where(x => x.ProductModelStockId == productModelStock.ID
                                                                       //&& x.ProductDate == Request.ProductDate && x.ExpireDate == Request.ExpireDate
                                                                       && x.IsActive == true
                                                                       //&&
                                                                       //CheckProductModelPropertySubproperty(x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(), Request.lstPropertySubProperties)
                                                                       && x.RangesSellPrice.Name.ToLower() == "main").FirstOrDefault().ID :
                    p.RangesSellPrice.Name.ToLower() == "province" || p.RangesSellPrice.Name.ToLower() == "city" ? _context.ProvinceCities.Where(x => x.ID == p.CoPrCiId).FirstOrDefault().ParentId :
                        p.RangesSellPrice.Name.ToLower() == "area" ? _context.Areas.Where(x => x.ID == p.AreaId).FirstOrDefault().ProvinceCityId :
                            p.RangesSellPrice.Name.ToLower() == "route" ? _context.Routes.Where(x => x.ID == p.RouteId).FirstOrDefault().AreaId : null
            }).OrderBy(x => x.Order).ToList();
        foreach (var item in lstSellPricesProductModel)
        {
            item.IsNode = IsNode(Request, productModelStock, item.ObjId);
        }
        //.Select(p => new ResultGetAllSellPricesProductModelReceiptDto
        //{
        //    Id = p.Id,
        //    ObjId = p.ObjId,
        //    Price = p.Price,
        //    CurrencyTypeName = p.CurrencyTypeName,
        //    RangesSellPriceName = p.RangesSellPriceName,
        //    Order = p.Order,
        //    Name = p.Name,
        //    ParentId = p.ParentId,
        //    IsNode = IsNode(Request,productModelStock, p.ObjId)
        //}).AsEnumerable();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllSellPricesProductModelReceiptDto>>()
        {
            Data = lstSellPricesProductModel,
            IsSuccess = true,
            Message = strMessage,
            ListCount = lstSellPricesProductModel.Count
        };
    }
}