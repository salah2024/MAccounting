using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllSellPricesProductModelForSellFactor;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllSellPricesProductModelForSellFactor;



public class GetAllSellPricesProductModelForSellFactorService : IGetAllSellPricesProductModelForSellFactorService
{
    private readonly IDataBaseContext _context;
    public GetAllSellPricesProductModelForSellFactorService(IDataBaseContext context)
    {
        _context = context;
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

    private bool IsNode(RequestGetAllSellPricesProductModelForSellFactorDto request, Guid? ObjId)
    {
        var lstSellPricesProductModel = _context.SellPricesProductModelStocks.Where(x => x.ProductModelStockId == request.ProductModelStockId)
            //&& x.ProductDate == PMS.ProductDate && x.ExpireDate == PMS.ExpireDate &&
            //CheckProductModelPropertySubproperty(x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(), PMS.lstPropertySubProperties))
            .Select(p => new GetAllParentSellPricesProductModelForSellFactorDto()
            {
                ParentId = p.RangesSellPrice.Name.ToLower() == "country"
                    ? _context.SellPricesProductModelStocks.Where(x => x.ProductModelStockId == request.ProductModelStockId
                                                                       //&& x.ProductDate == PMS.ProductDate && x.ExpireDate == PMS.ExpireDate
                                                                       && x.IsActive == true
                                                                       //&& CheckProductModelPropertySubproperty(x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(), PMS.lstPropertySubProperties)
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

    public ResultDto<List<ResultGetAllSellPricesProductModelForSellFactorDto>> GetAllSellPricesProductModelForSellFactor(RequestGetAllSellPricesProductModelForSellFactorDto Request)
    {
        var currentProductModelStock = _context.ProductModelStocks.Include(x => x.ProductModel).Include(x => x.ProductModelStockPropertySubProperties).Where(x => x.ID == Request.ProductModelStockId).FirstOrDefault();
        if (currentProductModelStock == null)
        {
            return new ResultDto<List<ResultGetAllSellPricesProductModelForSellFactorDto>>()
            {
                IsSuccess = false,
                Message = "the record was not found",
                Data = new List<ResultGetAllSellPricesProductModelForSellFactorDto>()
            };
        }
        //currentProductModelStockDto PMS = new currentProductModelStockDto
        //{
        //    ProductModelId = currentProductModelStock.ProductModelId,
        //    ProductDate = currentProductModelStock.ProductDate,
        //    ExpireDate = currentProductModelStock.ExpireDate,
        //    lstPropertySubProperties = currentProductModelStock.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList()
        //};

        //List<Guid> lstProductModelStockPropertySubProperty =
        //        _context.ProductModelStockPropertySubProperties.Where(z => z.ProductModelStockId == Request.ProductModelStockId).Select(x => x.PropertySubPropertyId).ToList();

        //List<clsProductModelStock> lstproductModelStock = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties)
        //    .Where(x => x.ProductModelId == currentProductModelStock.ProductModelId
        //                && x.ProductDate == Request.ProductDate
        //                && x.ExpireDate == Request.ExpireDate
        //                && x.StorehouseId == Request.StorehouseId
        //    ).ToList();
        //clsProductModelStock ProductModelStock = null;
        //if (lstproductModelStock.Count != 0)
        //{
        //    foreach (var item in lstproductModelStock)
        //    {
        //        if (CheckProductModelPropertySubproperty(item.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
        //                lstProductModelStockPropertySubProperty))
        //        {
        //            ProductModelStock = item;
        //            break;
        //        }
        //    }
        //}

        //if (ProductModelStock==null)
        //{
        //    return new ResultDto<List<ResultGetAllSellPricesProductModelForSellFactorDto>>()
        //    {
        //        Data = null,
        //        IsSuccess = false,
        //        Message = "no record find for this",
        //    };
        //}
        var lstSellPricesProductModel = _context.SellPricesProductModelStocks
            .Where(x => x.ProductModelStockId == currentProductModelStock.ID && x.IsActive == true)
            .Select(p => new ResultGetAllSellPricesProductModelForSellFactorDto()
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
                    ? _context.SellPricesProductModelStocks.Where(x => x.ProductModelStockId == Request.ProductModelStockId
                                                                       //&& x.ProductDate == PMS.ProductDate && x.ExpireDate == PMS.ExpireDate
                                                                       && x.IsActive == true
                                                                       //&&
                                                                       //CheckProductModelPropertySubproperty(x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(), PMS.lstPropertySubProperties)
                                                                       && x.RangesSellPrice.Name.ToLower() == "main").FirstOrDefault().ID :
                    p.RangesSellPrice.Name.ToLower() == "province" || p.RangesSellPrice.Name.ToLower() == "city" ? _context.ProvinceCities.Where(x => x.ID == p.CoPrCiId).FirstOrDefault().ParentId :
                        p.RangesSellPrice.Name.ToLower() == "area" ? _context.Areas.Where(x => x.ID == p.AreaId).FirstOrDefault().ProvinceCityId :
                            p.RangesSellPrice.Name.ToLower() == "route" ? _context.Routes.Where(x => x.ID == p.RouteId).FirstOrDefault().AreaId : null
            }).OrderBy(x => x.Order).ToList();
        //.Select(p => new ResultGetAllSellPricesProductModelForSellFactorDto
        //{
        //    Id = p.Id,
        //    ObjId = p.ObjId,
        //    Price = p.Price,
        //    CurrencyTypeName = p.CurrencyTypeName,
        //    RangesSellPriceName = p.RangesSellPriceName,
        //    Order = p.Order,
        //    Name = p.Name,
        //    ParentId = p.ParentId,
        //    IsNode = IsNode(PMS, p.ObjId)
        //}).AsEnumerable().ToList();

        List<ResultGetAllSellPricesProductModelForSellFactorDto> lstSPPM = new List<ResultGetAllSellPricesProductModelForSellFactorDto>();
        foreach (var item in lstSellPricesProductModel)
        {
            item.IsNode = IsNode(Request, item.ObjId);
            lstSPPM.Add(item);
        }
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllSellPricesProductModelForSellFactorDto>>()
        {
            Data = lstSPPM,
            IsSuccess = true,
            Message = strMessage,
            ListCount = lstSPPM.Count
        };
    }
}
