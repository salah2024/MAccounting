using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;

public class clsGetFinalPriceForStorehouseReceipt
{
    public static GetTwoTypeFinalPriceForStorehouseReceipt GetFinalPrice(IDataBaseContext _context, Guid StoreHouseReceiptId,
        UpdateStoreHouseReceiptFrm? updateFormStoreHouseReceipt, bool? blnAnswerBoolCSRAD, bool blnIsDoneCurrencyRound)
    {
        decimal? AllPrice = 0;
        decimal? AllSumPrice = 0;
        long AllCount = 0;
        List<ProductModelStoreHouseReceiptDto> lstProductModelStorehouseReceipt =
            _context.ProductModelStoreHouseReceipts.Include(x => x.OffType).Include(x => x.TaxAndTollType)
                .Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId).AsEnumerable()
                .Select(PMSHR => new ProductModelStoreHouseReceiptDto
                {
                    BuyPrice = PMSHR.BuyPrice,
                    HasTaxAndToll = PMSHR.HasTaxAndToll,
                    CarryPrice = PMSHR.CarryPrice,
                    Off = PMSHR.Off,
                    OffTypeName = PMSHR.OffType.Name,
                    AllCountRelateUnitBase = PMSHR.AllCount,
                    TaxValue = PMSHR.TaxValue,
                    TollValue = PMSHR.TollValue,
                    TaxAndTollValueType = PMSHR.TaxAndTollType == null ? "" : PMSHR.TaxAndTollType.Name
                }).ToList();


        if (blnAnswerBoolCSRAD != null)
        {
            ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
            if (blnAnswerBoolCSRAD.Value)
            {
                foreach (var item in lstProductModelStorehouseReceipt)
                {
                    AllPrice = 0;
                    AllPrice += item.AllCountRelateUnitBase * item.BuyPrice;
                    AllCount += item.AllCountRelateUnitBase;

                    if (item.Off != 0)
                    {
                        if (item.OffTypeName == "%")
                        {
                            AllPrice -= (item.BuyPrice * item.AllCountRelateUnitBase * item.Off) / 100;
                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
                            }
                        }
                        else if (item.OffTypeName.ToLower() == "currency")
                        {
                            AllPrice -= item.AllCountRelateUnitBase * item.Off;
                        }
                    }
                    if (item.HasTaxAndToll == true)
                    {
                        if (item.TaxAndTollValueType != null)
                        {
                            if (item.TaxAndTollValueType == "%")
                                AllPrice += AllPrice * ((item.TaxValue + item.TollValue) / 100);
                            else if (item.TaxAndTollValueType.ToLower() == "currency")
                                AllPrice += item.AllCountRelateUnitBase * (item.TaxValue + item.TollValue);
                        }
                    }

                    AllPrice += item.CarryPrice == null ? 0 : item.CarryPrice;
                    AllSumPrice += AllPrice;
                }
            }
            else
            {
                foreach (var item in lstProductModelStorehouseReceipt)
                {
                    AllPrice = 0;
                    AllPrice += item.AllCountRelateUnitBase * item.BuyPrice;
                    AllCount += item.AllCountRelateUnitBase;

                    if (item.HasTaxAndToll == true)
                    {
                        if (item.TaxAndTollValueType != null)
                        {
                            if (item.TaxAndTollValueType == "%")
                                AllPrice += AllPrice * ((item.TaxValue + item.TollValue) / 100);
                            else if (item.TaxAndTollValueType.ToLower() == "currency")
                                AllPrice += item.AllCountRelateUnitBase * (item.TaxValue + item.TollValue);
                        }
                    }

                    if (item.Off != 0)
                    {
                        if (item.OffTypeName == "%")
                        {
                            AllPrice -= (item.BuyPrice * item.AllCountRelateUnitBase * item.Off) / 100;
                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
                            }
                        }
                        else if (item.OffTypeName.ToLower() == "currency")
                        {
                            AllPrice -= item.AllCountRelateUnitBase * item.Off;
                        }
                    }
                    AllPrice += item.CarryPrice == null ? 0 : item.CarryPrice;
                    AllSumPrice += AllPrice;
                }
            }
        }

        decimal AllFinalPrice = AllSumPrice == null ? 0 : AllSumPrice.Value;

        clsStoreHouseReceipt? currentStoreHouseReceipt = _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType).FirstOrDefault(x => x.ID == StoreHouseReceiptId);
        decimal offOnStoreHouseReceipt = currentStoreHouseReceipt == null ? 0 : currentStoreHouseReceipt.OffOnStoreHouseReceipt;

        if (AllFinalPrice != 0)
        {
            if (updateFormStoreHouseReceipt == null)
            {
                string offOnStoreHouseReceiptTypeName = currentStoreHouseReceipt.OffOnStoreHouseReceiptType.Name;
                if (offOnStoreHouseReceiptTypeName == "%")
                {
                    AllFinalPrice -= (AllFinalPrice * offOnStoreHouseReceipt) / 100;
                }
                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                {
                    AllFinalPrice -= offOnStoreHouseReceipt;
                }
            }
            else
            {
                var OffOnStoreHouseReceiptType = _context.BaseInfos.Where(x => x.ID == updateFormStoreHouseReceipt.OffOnStoreHouseReceiptTypeId).FirstOrDefault();
                string offOnStoreHouseReceiptTypeName = OffOnStoreHouseReceiptType.Name;
                offOnStoreHouseReceipt = updateFormStoreHouseReceipt.OffOnStoreHouseReceipt;
                if (offOnStoreHouseReceiptTypeName == "%")
                {
                    AllFinalPrice -= (AllFinalPrice * offOnStoreHouseReceipt) / 100;
                }
                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                {
                    AllFinalPrice -= offOnStoreHouseReceipt;
                }
            }

            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
            if (blnIsDoneCurrencyRound)
            {
                AllFinalPrice = Math.Round(AllFinalPrice);
            }
        }

        GetTwoTypeFinalPriceForStorehouseReceipt result = new GetTwoTypeFinalPriceForStorehouseReceipt
        {
            FinalPriceWithoutFactorOff = AllSumPrice == null ? 0 : AllSumPrice.Value,
            FinalPriceWithFactorOff = AllFinalPrice,
            AllCount = AllCount
        };
        return result;
    }
}