using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.UpdateProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.Common.CountRelateUnitBase;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.InsertNewProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.UpdateProductModelStoreHouseReceiptValues;

public class UpdateProductModelStoreHouseReceiptValuesService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IUpdateProductModelStoreHouseReceiptValuesService
{
    private IDataBaseContext _context = context;
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private bool? blnAnswerBool = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public ResultDto UpdateProductModelStoreHouseReceiptValues(UpdateProductModelStoreHouseReceiptValuesFrm reqFrm)
    {
        //Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);
        var result = _context.ProductModelStoreHouseReceiptValuess.FirstOrDefault(c => c.ID == reqFrm.ProductModelStoreHouseReceiptValuesId);
        if (result != null)
        {
            //string strStorehouseName = "";
            //bool IsHasChild = _context.Storehouses.Any(x => x.ParentId == reqFrm.StorehouseId);
            //if (!IsHasChild)
            //{
            clsProductModelStoreHouseReceipt? ProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts
                .Where(x => x.ID == result.ProductModelStoreHouseReceiptId).FirstOrDefault();

            List<ProductModelUnitsForINPMSHRVDto> AllProductModelUnits = _context.ProductModelUnits
                .Where(x => x.IsActive == true && x.ProductModelId == ProductModelStoreHouseReceipt.ProductModelId)
                .OrderByDescending(x => x.Level)
                .Select(item => new ProductModelUnitsForINPMSHRVDto
                {
                    Count = item.Count,
                    UnitId = item.UnitId,
                }).ToList();


            long lngAllCount = 0;
            List<RequestForGetCountRelateUnitBase> lstCountRelateUnitBase = new List<RequestForGetCountRelateUnitBase>();

            List<GetAllCountRelateUnitBaseForUpdatePMSHRVDto> lstProductModelStoreHouseReceiptValues = _context.ProductModelStoreHouseReceiptValuess.Include(x => x.ProductModelStoreHouseReceipt)
                .Where(x => x.ProductModelStoreHouseReceiptId == result.ProductModelStoreHouseReceiptId).AsEnumerable()
                .Select(x => new GetAllCountRelateUnitBaseForUpdatePMSHRVDto()
                {
                    Count = x.Count,
                    ProductUnitId = x.ProductUnitId
                }).ToList();

            ///کل ثبت شده های قبلی را جمع میزند
            foreach (var item in lstProductModelStoreHouseReceiptValues)
            {
                lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
                {
                    Count = item.Count,
                    ProductUnitId = item.ProductUnitId
                });
            }
            ///منهای مقداری که قرار است تغییر یابد میکند
            lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
            {
                Count = (-1) * result.Count,
                ProductUnitId = result.ProductUnitId
            });
            ///مقدار تغییر یافته را جمع مینماید
            lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
            {
                Count = reqFrm.Count,
                ProductUnitId = reqFrm.UnitId
            });
            List<Guid> lstProductModelId = new List<Guid>();
            lstProductModelId.Add(ProductModelStoreHouseReceipt.ProductModelId);
            lngAllCount = CountRelateUnitBaseService.Execute(_context, lstProductModelId, lstCountRelateUnitBase);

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

            decimal? PriceOffCurrentPM = clsCalculatePriceOffCurrentProduct.CalculatePriceOffCurrentProduct(_context, ProductModelStoreHouseReceipt);
            ProductModelStoreHouseReceipt.AllPrice = PriceOffCurrentPM;

            clsStoreHouseReceipt? storeHouseReceipt = _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType).FirstOrDefault(x => x.ID == ProductModelStoreHouseReceipt.StoreHouseReceiptId);


            #region IsDoneCurrencyRound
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
            #endregion

            GetTwoTypeFinalPriceForStorehouseReceipt FinalPriceForStorehouseReceipt = clsGetFinalPriceForStorehouseReceipt.GetFinalPrice(_context, ProductModelStoreHouseReceipt.StoreHouseReceiptId, null, blnAnswerBool, blnIsDoneCurrencyRound);
            long lngAllCountSHR = FinalPriceForStorehouseReceipt.AllCount;


            if (storeHouseReceipt != null)
            {
                storeHouseReceipt.CountOfProductModel = lngAllCountSHR + lngAllCount;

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

                storeHouseReceipt.AllPrice = FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff + PriceOffCurrentPM;
                //میزان تخفیف کل فاکتور از مبلغ محصول جاری کسر میشود
                //storeHouseReceipt.AllPriceWithFactorOff = FinalPriceForStorehouseReceipt.FinalPriceWithFactorOff + (PriceOffCurrentPM - dCurrentProductPrice);

            }
            //مقدار محاسبه شده برای محصول جاری در مقدار محصول آپدیت میشود
            ProductModelStoreHouseReceipt.AllCount = lngAllCount;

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
                result.ProductUnitId = reqFrm.UnitId;
                result.Count = reqFrm.Count;
                result.UpdaterId = gCurrentUserId;
                result.UpdateDateTime = _now;
                _context.SaveChanges();

                string strMessage = ConstantKeys.UpdateDoneSuccessfully;// "Update was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "insert was not done correctly, unit selected is invalid"
                };
            }
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;// "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}
