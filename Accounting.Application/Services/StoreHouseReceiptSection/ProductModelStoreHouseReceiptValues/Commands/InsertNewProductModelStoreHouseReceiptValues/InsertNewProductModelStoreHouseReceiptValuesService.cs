using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.InsertNewProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.Common.CountRelateUnitBase;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllCountRelateUnitBaseForPMSHRV;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.InsertNewProductModelStoreHouseReceiptValues;



public class InsertNewProductModelStoreHouseReceiptValuesService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertNewProductModelStoreHouseReceiptValuesService
{
    private IDataBaseContext _context = context;
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private bool? blnAnswerBool = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public ResultDto<ProductModelStoreHouseReceiptValuesDto> InsertNewProductModelStoreHouseReceiptValues(InsertNewProductModelStoreHouseReceiptValuesFrm reqFrm)
    {
        //try
        //{
        //string strStorehouseName = "";
        //bool IsHasChild = _context.Storehouses.Any(x => x.ParentId == reqFrm.StorehouseId);
        //if (!IsHasChild)
        //{

        //Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);

        clsProductModelStoreHouseReceipt ProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts.Include(x => x.TaxAndTollType).Include(x => x.OffType)
            .Where(x => x.ID == reqFrm.ProductModelStoreHouseReceiptId).FirstOrDefault();

        List<ProductModelUnitsForINPMSHRVDto> AllProductModelUnits = _context.ProductModelUnits
            .Where(x => x.IsActive == true && x.ProductModelId == ProductModelStoreHouseReceipt.ProductModelId)
            .OrderByDescending(x => x.Level)
            .Select(item => new ProductModelUnitsForINPMSHRVDto
            {
                Count = item.Count,
                UnitId = item.UnitId,
            }).ToList();

        //بررسی صحت واحد وارد شده، که جزو واحدهای این مدل میباشد یا نه
        bool blnCheck = false;
        foreach (var item in AllProductModelUnits)
        {
            if (item.UnitId == reqFrm.UnitId)
            {
                blnCheck = true;
                break;
            }
        }
        if (blnCheck)
        {
            clsProductModelStoreHouseReceiptValues ProductModelStoreHouseReceiptValues = new clsProductModelStoreHouseReceiptValues()
            {
                ProductModelStoreHouseReceiptId = reqFrm.ProductModelStoreHouseReceiptId,
                ProductUnitId = reqFrm.UnitId,
                Count = reqFrm.Count,
                CreatorId = gCurrentUserId,
                InsertDateTime = _now
                //StorehouseId = reqFrm.StorehouseId,
            };
            _context.ProductModelStoreHouseReceiptValuess.Add(ProductModelStoreHouseReceiptValues);

            long lngAllCount = 0;
            List<RequestForGetCountRelateUnitBase> lstCountRelateUnitBase = new List<RequestForGetCountRelateUnitBase>();

            List<GetAllCountRelateUnitBaseForPMSHRVDto> lstProductModelStoreHouseReceiptValues = _context.ProductModelStoreHouseReceiptValuess.Include(x => x.ProductModelStoreHouseReceipt)
                .Where(x => x.ProductModelStoreHouseReceiptId == reqFrm.ProductModelStoreHouseReceiptId).AsEnumerable()
                .Select(x => new GetAllCountRelateUnitBaseForPMSHRVDto()
                {
                    Count = x.Count,
                    ProductUnitId = x.ProductUnitId
                    //CountRelateUnitBase = CountRelateUnitBaseService.Execute(_context, x.ProductModelStoreHouseReceipt.ProductModelId, x.Count, x.ProductUnitId)
                }).ToList();

            foreach (var item in lstProductModelStoreHouseReceiptValues)
            {
                lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
                {
                    Count = item.Count,
                    ProductUnitId = item.ProductUnitId
                });
            }

            lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
            {
                Count = reqFrm.Count,
                ProductUnitId = reqFrm.UnitId
            });
            List<Guid> lstProductModelId = new List<Guid>();
            lstProductModelId.Add(ProductModelStoreHouseReceipt.ProductModelId);
            //محاسبه تعداد، مدل جاری
            lngAllCount = CountRelateUnitBaseService.Execute(_context, lstProductModelId, lstCountRelateUnitBase);

            ProductModelStoreHouseReceipt.AllCount = lngAllCount;

            decimal? PriceOffCurrentPM = clsCalculatePriceOffCurrentProduct.CalculatePriceOffCurrentProduct(_context, ProductModelStoreHouseReceipt);
            ProductModelStoreHouseReceipt.AllPrice = PriceOffCurrentPM;

            List<Guid> lstProductModelId1 = new List<Guid>();
            List<clsProductModelStoreHouseReceipt> lstPMSHR =
                _context.ProductModelStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == ProductModelStoreHouseReceipt.StoreHouseReceiptId).ToList();
            foreach (var item in lstPMSHR)
            {
                ///غیر از مدل جاری مابقی مدلهای داخل فاکتور خرید به لیست اضافه میشوند
                if (item.ProductModelId != ProductModelStoreHouseReceipt.ProductModelId)
                    lstProductModelId1.Add(item.ProductModelId);
            }
            ///محاسبه کل محصولات موجود در فاکتور خرید، غیر از محصول جاری


            //long lngAllCountSHR = CountRelateUnitBaseService.Execute(_context, lstProductModelId1, lstCountRelateUnitBase);
            clsStoreHouseReceipt? storeHouseReceipt =
                _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType)
                                           .Include(x => x.StoreHouseReceiptOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                           .FirstOrDefault(x => x.ID == ProductModelStoreHouseReceipt.StoreHouseReceiptId);

            if (storeHouseReceipt != null)
            {
                Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
                clsBaseInfo BaseInfo1 =
                    _context.BaseInfos.Include(x => x.BaseInfoTranslates).Single(x => x.ID == CurrentCurrencyId);
                string CurrentCurrencyName = BaseInfo1.Name;

                //در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
                bool blnIsDoneCurrencyRound = false;
                if (CurrentCurrencyName.ToLower() == "rial")
                {
                    blnIsDoneCurrencyRound = true;
                }


                string currentCurrencyName = storeHouseReceipt.StoreHouseReceiptOtherCurrencies.FirstOrDefault() != null ?
                    storeHouseReceipt.StoreHouseReceiptOtherCurrencies.First().CurrencyType.Name : "";

                if (currentCurrencyName.ToLower() != "rial")
                {
                    blnIsDoneCurrencyRound = false;
                }
                else if (currentCurrencyName.ToLower() == "rial")
                {
                    blnIsDoneCurrencyRound = true;
                }

                GetTwoTypeFinalPriceForStorehouseReceipt FinalPriceForStorehouseReceipt = clsGetFinalPriceForStorehouseReceipt.GetFinalPrice(_context, ProductModelStoreHouseReceipt.StoreHouseReceiptId, null, blnAnswerBool, blnIsDoneCurrencyRound);
                long lngAllCountSHR = FinalPriceForStorehouseReceipt.AllCount;


                storeHouseReceipt.CountOfProductModel = lngAllCountSHR + lngAllCount;
                storeHouseReceipt.AllPrice = FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff + PriceOffCurrentPM;

                //محاسبه مقدار تخفیف کل فاکتور برای محصول جاری
                decimal dCurrentProductPrice = 0;
                decimal offOnStoreHouseReceipt = storeHouseReceipt == null ? 0 : storeHouseReceipt.OffOnStoreHouseReceipt;
                string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                if (offOnStoreHouseReceiptTypeName == "%")
                {
                    decimal dPriceOffCurrentPM = PriceOffCurrentPM != null ? PriceOffCurrentPM.Value : 0;
                    dCurrentProductPrice -= (dPriceOffCurrentPM * offOnStoreHouseReceipt) / 100;
                }
                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                {
                    dCurrentProductPrice -= offOnStoreHouseReceipt;
                }

                //میزان تخفیف کل فاکتور از مبلغ محصول جاری کسر میشود
                //storeHouseReceipt.AllPriceWithFactorOff = FinalPriceForStorehouseReceipt.FinalPriceWithFactorOff + (PriceOffCurrentPM - dCurrentProductPrice);
            }

            _context.SaveChanges();

            ProductModelStoreHouseReceiptValuesDto ProductModelStoreHouseReceiptValuesDto =
                new ProductModelStoreHouseReceiptValuesDto
                {
                    ProductModelStoreHouseReceiptValueId = ProductModelStoreHouseReceiptValues.ID,
                    //CountRelateUnitBase = GetCountRelateUnitBase(AllProductModelUnits, reqFrm.Count, reqFrm.UnitId)
                };

            string strMessage = ConstantKeys.InsertDoneSuccessfully; //"insert was done correctly";
            return new ResultDto<ProductModelStoreHouseReceiptValuesDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = ProductModelStoreHouseReceiptValuesDto
            };
        }
        else
        {
            return new ResultDto<ProductModelStoreHouseReceiptValuesDto>()
            {
                IsSuccess = false,
                Message = "insert was not done correctly, unit selected is invalid",
                Data = null
            };
        }
        //}
        //else
        //{
        //    clsStorehouse Storehouse = _context.Storehouses.FirstOrDefault(x => x.ID == reqFrm.StorehouseId);
        //    if (Storehouse != null)
        //    {
        //        strStorehouseName = Storehouse.Name;
        //    }
        //    string strMessage = "insert was not done correctly, storehouse selected is invalid, " + strStorehouseName;
        //    return new ResultDto<ProductModelStoreHouseReceiptValuesDto>()
        //    {
        //        IsSuccess = false,
        //        Message = strMessage,
        //        Data = null
        //    };
        //}
    }
}