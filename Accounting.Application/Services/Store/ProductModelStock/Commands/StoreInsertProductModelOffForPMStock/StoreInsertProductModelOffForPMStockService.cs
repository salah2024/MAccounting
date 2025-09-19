using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.StoreInsertProductModelOffForPMStock;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.Store.ProductModelStock.Commands.StoreInsertProductModelOffForPMStock;

public class StoreInsertProductModelOffForPMStockService: IStoreInsertProductModelOffForPMStockService
{
    private IDataBaseContext _context;
    public StoreInsertProductModelOffForPMStockService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertNewProductModelOffForPMStockInDateDto> InsertProductModelOffForPMStock(RequestInsertProductModelOffForPMStockDto Request)
    {
        bool HasActiveOffOrGiftNow = _context.ProductModelOffInDates.Any(x => x.ProductModelId == Request.ProductModelId
                                                                              && ((Request.FromDate > x.FromDate && Request.FromDate <= x.ToDate) || (Request.ToDate > x.FromDate && Request.ToDate <= x.ToDate)));

        if (HasActiveOffOrGiftNow)
        {
            return new ResultDto<ResultInsertNewProductModelOffForPMStockInDateDto>
            {
                Data = new ResultInsertNewProductModelOffForPMStockInDateDto(),
                IsSuccess = false,
                Message = "There is an active discount or gift program for the selected product"
                //برنامه فعال تخفیف یا جایزه برای محصول انتخابی وجود دارد
            };
        }
        clsBaseInfo ValueType = _context.BaseInfos
            .Where(x => x.BaseInfoType.Name.ToLower() == "productmodeloffusefor" &&
                        x.Name.ToLower() == "store")
            .OrderBy(x => x.Order).FirstOrDefault();

        Guid PMSOffId = Guid.NewGuid();
        clsProductModelOffInDate productModelOffInDate = new clsProductModelOffInDate
        {
            ID = PMSOffId,
            ProductModelId = Request.ProductModelId,
            FromDate = Request.FromDate,
            ToDate = Request.ToDate,
            UseForId = ValueType.ID,
            UnitId = Request.UnitId
        };
        foreach (var item in Request.lstOffs)
        {
            clsProductModelOffInDateDetailsOff productModelOffInDateDetailsOff = new clsProductModelOffInDateDetailsOff
            {
                ProductModelOffInDateId = PMSOffId,
                OffTypeId = item.OffTypeId,
                OffValue = item.OffValue,
                Value = item.Value,
            };
            _context.ProductModelOffInDateDetailsOffs.Add(productModelOffInDateDetailsOff);
        }
        foreach (var item in Request.lstGifts)
        {
            Guid ProductModelOffInDateDetailsGiftId = Guid.NewGuid();
            clsProductModelOffInDateDetailsGift productModelOffInDateDetailsGift = new clsProductModelOffInDateDetailsGift
            {
                ID = ProductModelOffInDateDetailsGiftId,
                ProductModelOffInDateId = PMSOffId,
                //UnitId = item.UnitId,
                Value = item.Value,
            };
            _context.ProductModelOffInDateDetailsGifts.Add(productModelOffInDateDetailsGift);
            foreach (var GiftValue in item.lstGiftValues)
            {
                clsProductModelOffInDateDetailsGiftValues productModelOffInDateDetailsGiftValues =
                    new clsProductModelOffInDateDetailsGiftValues
                    {
                        UnitId = GiftValue.UnitId,
                        Value = GiftValue.Value,
                        ProductModelId = GiftValue.ProductModelId,
                        productModelOffInDateDetailsGiftId = ProductModelOffInDateDetailsGiftId
                    };
                _context.ProductModelOffInDateDetailsGiftValues.Add(productModelOffInDateDetailsGiftValues);
            }
        }
        _context.ProductModelOffInDates.Add(productModelOffInDate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertNewProductModelOffForPMStockInDateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertNewProductModelOffForPMStockInDateDto
            {
                ProductModelOffInDateId = productModelOffInDate.ID
            },
        };
    }
}