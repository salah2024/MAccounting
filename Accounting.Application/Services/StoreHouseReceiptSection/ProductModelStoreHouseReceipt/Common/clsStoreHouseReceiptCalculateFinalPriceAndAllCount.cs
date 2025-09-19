using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;

public class clsStoreHouseReceiptCalculateFinalPriceAndAllCount
{
    public static GetTwoTypeFinalPriceForStorehouseReceipt Execute(IDataBaseContext _context, Guid? ProductModelStorehouseReceiptId, Guid StoreHouseReceiptId, bool? blnAnswerBool, bool blnIsDoneCurrencyRound)//, List<RequestForGetCountRelateUnitBase> lstCountAndProductUnit)
    {
        //long lngCount = 0;

        decimal? AllPrice = 0;
        decimal? AllSumPrice = 0;
        long AllCount = 0;

        List<ProductModelStoreHouseReceiptDto> lstProductModelStorehouseReceipt = new List<ProductModelStoreHouseReceiptDto>();
        if (ProductModelStorehouseReceiptId != null)
        {
            lstProductModelStorehouseReceipt =
            _context.ProductModelStoreHouseReceipts.Include(x => x.OffType).Include(x => x.TaxAndTollType)
                .Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId && x.ID != ProductModelStorehouseReceiptId).AsEnumerable()
                .Select(PMSHR => new ProductModelStoreHouseReceiptDto
                {
                    ProductModelId = PMSHR.ProductModelId,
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
        }
        else
        {
            lstProductModelStorehouseReceipt =
            _context.ProductModelStoreHouseReceipts.Include(x => x.OffType).Include(x => x.TaxAndTollType)
                .Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId).AsEnumerable()
                .Select(PMSHR => new ProductModelStoreHouseReceiptDto
                {
                    ProductModelId = PMSHR.ProductModelId,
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
        }

        if (blnAnswerBool != null)
        {
            ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
            if (blnAnswerBool.Value)
            {
                foreach (var item in lstProductModelStorehouseReceipt)
                {
                    //var AllProductModelUnits = _context.ProductModelUnits.Where(x => x.IsActive == true && x.ProductModelId == item.ProductModelId)
                    //    .OrderByDescending(x => x.Level).ToList();
                    //bool blnCheck = false;
                    //foreach (var countProductUnit in lstCountAndProductUnit)
                    //{
                    //    foreach (var unit in AllProductModelUnits)
                    //    {
                    //        if (unit.UnitId == countProductUnit.ProductUnitId)
                    //        {
                    //            blnCheck = true;
                    //        }
                    //        if (blnCheck)
                    //        {
                    //            lngCount += countProductUnit.Count * (unit.Count == 0 ? 1 : unit.Count);
                    //            blnCheck = false;
                    //        }
                    //    }
                    //}


                    AllPrice = 0;
                    AllPrice += item.AllCountRelateUnitBase * item.BuyPrice;
                    AllCount += item.AllCountRelateUnitBase;

                    if (item.Off != 0)
                    {
                        if (item.OffTypeName == "%")
                        {
                            AllPrice -= item.BuyPrice * item.AllCountRelateUnitBase * item.Off / 100;
                            if (blnIsDoneCurrencyRound)
                            {
                                AllPrice = Math.Round(AllPrice == null ? 0 : AllPrice.Value);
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
                    //var AllProductModelUnits = _context.ProductModelUnits.Where(x => x.IsActive == true && x.ProductModelId == item.ProductModelId)
                    //    .OrderByDescending(x => x.Level).ToList();
                    //bool blnCheck = false;
                    //foreach (var countProductUnit in lstCountAndProductUnit)
                    //{
                    //    foreach (var unit in AllProductModelUnits)
                    //    {
                    //        if (unit.UnitId == countProductUnit.ProductUnitId)
                    //        {
                    //            blnCheck = true;
                    //        }
                    //        if (blnCheck)
                    //        {
                    //            lngCount += countProductUnit.Count * (unit.Count == 0 ? 1 : unit.Count);
                    //            blnCheck = false;
                    //        }
                    //    }
                    //}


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
                            AllPrice -= item.BuyPrice * item.AllCountRelateUnitBase * item.Off / 100;
                            if (blnIsDoneCurrencyRound)
                            {
                                AllPrice = Math.Round(AllPrice == null ? 0 : AllPrice.Value);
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

        //clsStoreHouseReceipt currentStoreHouseReceipt = _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType).FirstOrDefault(x => x.ID == StoreHouseReceiptId);
        //decimal offOnStoreHouseReceipt = currentStoreHouseReceipt == null ? 0 : currentStoreHouseReceipt.OffOnStoreHouseReceipt;

        //if (updateFormStoreHouseReceipt == null)
        //{
        //string offOnStoreHouseReceiptTypeName = currentStoreHouseReceipt.OffOnStoreHouseReceiptType.Name;
        //if (offOnStoreHouseReceiptTypeName == "%")
        //{
        //    AllFinalPrice -= AllFinalPrice * offOnStoreHouseReceipt / 100;
        //}
        //else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
        //{
        //    AllFinalPrice -= offOnStoreHouseReceipt;
        //}
        //}
        //else
        //{
        //    var OffOnStoreHouseReceiptType = _context.BaseInfos.Where(x => x.ID == updateFormStoreHouseReceipt.OffOnStoreHouseReceiptTypeId).FirstOrDefault();
        //    string offOnStoreHouseReceiptTypeName = OffOnStoreHouseReceiptType.Name;
        //    offOnStoreHouseReceipt = updateFormStoreHouseReceipt.OffOnStoreHouseReceipt;
        //    if (offOnStoreHouseReceiptTypeName == "%")
        //    {
        //        AllFinalPrice -= AllFinalPrice * offOnStoreHouseReceipt / 100;
        //    }
        //    else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
        //    {
        //        AllFinalPrice -= offOnStoreHouseReceipt;
        //    }
        //}

        GetTwoTypeFinalPriceForStorehouseReceipt result = new GetTwoTypeFinalPriceForStorehouseReceipt
        {
            FinalPriceWithoutFactorOff = AllSumPrice == null ? 0 : AllSumPrice.Value,
            //FinalPriceWithFactorOff = AllFinalPrice,
            AllCount = AllCount
        };

        return result;
    }
}
