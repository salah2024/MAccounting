using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.DeleteProductModelStoreHouseReceipt;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.DeleteProductModelStoreHouseReceipt;

public class DeleteProductModelStoreHouseReceiptService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IDeleteProductModelStoreHouseReceiptService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _UserId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private bool? blnAnswerBool = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public async Task<ResultDto> DeleteProductModelStoreHouseReceipt(RequestDeleteProductModelStoreHouseReceiptDto request)
    {
        var ProductModelStoreHouseReceipt = await _context.ProductModelStoreHouseReceipts.FirstOrDefaultAsync(c => c.ID == request.ProductModelStoreHouseReceiptId);
        if (ProductModelStoreHouseReceipt != null)
        {
            clsStoreHouseReceipt? storeHouseReceipt = await _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType)
                                                                     .Include(x => x.StoreHouseReceiptOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                          .FirstOrDefaultAsync(x => x.ID == ProductModelStoreHouseReceipt.StoreHouseReceiptId);

            if (storeHouseReceipt != null)
            {
                if (storeHouseReceipt.Confirm == true)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "this factor has confirmed, can not delete it"
                    };

                }
                clsStoreHouseReceiptOtherCurrency? storeHouseReceiptOtherCurrency = null;
                CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
                CurrencyEnum enumToCurrency = CurrencyEnum.Rial;

                Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
                List<clsBaseInfo> lstBaseInfoAll = await _context.BaseInfos.Include(x => x.BaseInfoType).ToListAsync();
                clsBaseInfo BaseInfo1 = lstBaseInfoAll.First(x => x.ID == CurrentCurrencyId);
                string FromCurrency = BaseInfo1.Name;
                string ToCurrency = "";


                bool blnIsDoneCurrencyRound = false;
                bool blnIsDoneCurrencyChanged = false;

                ProductModelStoreHouseReceipt.IsDeleted = true;
                ProductModelStoreHouseReceipt.RemoveDateTime = _now;
                ProductModelStoreHouseReceipt.DeleterId = _UserId;
                await _context.SaveChangesAsync();


                ///محاسبه کل محصولات موجود در فاکتور خرید، غیر از محصول جاری
                GetTwoTypeFinalPriceForStorehouseReceipt FinalPriceForStorehouseReceipt =
                    clsStoreHouseReceiptCalculateFinalPriceAndAllCount.Execute(_context, null, ProductModelStoreHouseReceipt.StoreHouseReceiptId, blnAnswerBool, blnIsDoneCurrencyRound);//, lstCountRelateUnitBase);
                long lngAllCountSHR = FinalPriceForStorehouseReceipt.AllCount;

                if (storeHouseReceipt.StoreHouseReceiptOtherCurrencies.Count != 0)
                {
                    storeHouseReceiptOtherCurrency = storeHouseReceipt.StoreHouseReceiptOtherCurrencies.FirstOrDefault();
                    if (storeHouseReceiptOtherCurrency != null)
                    {
                        if (CurrentCurrencyId != storeHouseReceiptOtherCurrency.CurrencyTypeId)
                        {
                            ToCurrency = storeHouseReceiptOtherCurrency.CurrencyType.Name;
                            blnIsDoneCurrencyChanged = true;
                        }
                    }
                }


                if (ToCurrency != "")
                {
                    if (ToCurrency.ToLower() != "rial")
                    {
                        blnIsDoneCurrencyRound = false;
                    }
                    else if (ToCurrency.ToLower() == "rial")
                    {
                        blnIsDoneCurrencyRound = true;
                    }
                }
                else
                {
                    if (FromCurrency.ToLower() != "rial")
                    {
                        blnIsDoneCurrencyRound = false;
                    }
                    else if (FromCurrency.ToLower() == "rial")
                    {
                        blnIsDoneCurrencyRound = true;
                    }
                }


                switch (FromCurrency.ToLower())
                {
                    case "rial":
                        enumFromCurrency = CurrencyEnum.Rial;
                        break;
                    case "dolar":
                        enumFromCurrency = CurrencyEnum.Dolar;
                        break;
                    case "$":
                        enumFromCurrency = CurrencyEnum.Dolar;
                        break;
                    case "dinar":
                        enumFromCurrency = CurrencyEnum.Dinar;
                        break;
                    case "euro":
                        enumFromCurrency = CurrencyEnum.Euro;
                        break;
                    case "pond":
                        enumFromCurrency = CurrencyEnum.Pond;
                        break;
                    default:
                        break;
                }


                switch (ToCurrency.ToLower())
                {
                    case "rial":
                        enumToCurrency = CurrencyEnum.Rial;
                        break;
                    case "dolar":
                        enumToCurrency = CurrencyEnum.Dolar;
                        break;
                    case "$":
                        enumToCurrency = CurrencyEnum.Dolar;
                        break;
                    case "dinar":
                        enumToCurrency = CurrencyEnum.Dinar;
                        break;
                    case "euro":
                        enumToCurrency = CurrencyEnum.Euro;
                        break;
                    case "pond":
                        enumToCurrency = CurrencyEnum.Pond;
                        break;
                    default:
                        break;
                }

                clsCurrencyConversionRate? currencyConversionRate = null;



                storeHouseReceipt.CountOfProductModel = FinalPriceForStorehouseReceipt.AllCount;
                //مجموع هزینه محصولات فاکتور و محصول جاری
                decimal? AllFinalPriceWithoutFactorOff = FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff;
                ///هزینه بدون تخفیف فاکتور
                storeHouseReceipt.AllPrice = AllFinalPriceWithoutFactorOff;
                decimal? AllFinalPriceWithFactorOff = AllFinalPriceWithoutFactorOff;
                string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                decimal offOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;
                if (offOnStoreHouseReceiptTypeName == "%")
                {
                    AllFinalPriceWithFactorOff -= (FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff) * (offOnStoreHouseReceipt / 100);
                }
                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                {
                    AllFinalPriceWithFactorOff -= offOnStoreHouseReceipt;
                }

                ///هزینه با تخفیف فاکتور
                storeHouseReceipt.AllPriceWithFactorOff = AllFinalPriceWithFactorOff;// + FinalPriceForCurrentPM.FinalPriceWithFactorOff;

                if (blnIsDoneCurrencyChanged)
                {
                    currencyConversionRate = await _context.CurrencyConversionRates.FirstOrDefaultAsync(x => x.IsActive == true && x.FromCurrency == enumFromCurrency && x.ToCurrency == enumToCurrency);
                    if (currencyConversionRate != null)
                    {
                        decimal AllFinalPriceWithoutFactorOffInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPriceWithoutFactorOff);
                        decimal AllFinalPriceWithFactorOffInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPriceWithFactorOff);

                        storeHouseReceipt.AllPriceInBaseCurrency = AllFinalPriceWithoutFactorOffInBaseCurrency;
                        storeHouseReceipt.AllPriceWithFactorOffInBaseCurrency = AllFinalPriceWithFactorOffInBaseCurrency;
                    }
                }

                await _context.SaveChangesAsync();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = ConstantKeys.DeleteDoneSuccessfully //"Delete was successful"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = ConstantKeys.RecordNotFound
                };
            }
        }

        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound//"No record found"
            };
        }
    }
}