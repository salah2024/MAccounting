using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.StoreHouseReceipt;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;

public class clsCalculatePriceOffCurrentProduct
{
    public static decimal? CalculatePriceOffCurrentProduct(IDataBaseContext _context, clsProductModelStoreHouseReceipt item)
    {
        decimal TaxValue = item.TaxValue != null ? item.TaxValue.Value : 0;
        decimal TollValue = item.TollValue != null ? item.TollValue.Value : 0;
        decimal AllPrice = 0;
        AllPrice += item.AllCount * item.BuyPrice;
        if (item.Off != 0)
        {
            if (item.OffType != null)
            {
                if (item.OffType.Name == "%")
                {
                    AllPrice -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                    AllPrice = Math.Round(AllPrice);
                }
                else if (item.OffType.Name.ToLower() == "currency")
                {
                    AllPrice -= item.Off;
                }
            }
            else
            {
                clsBaseInfo OffType = _context.BaseInfos.Where(x => x.ID == item.OffTypeId).FirstOrDefault();
                if (OffType.Name == "%")
                {
                    AllPrice -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                    AllPrice = Math.Round(AllPrice);
                }
                else if (OffType.Name.ToLower() == "currency")
                {
                    AllPrice -= item.Off;
                }
            }
        }

        if (item.HasTaxAndToll == true)
        {
            if (item.TaxAndTollType != null)
            {
                if (item.TaxAndTollType.Name == "%")
                    AllPrice += AllPrice * ((TaxValue + TollValue) / 100);
                else if (item.TaxAndTollType.Name.ToLower() == "currency")
                    AllPrice += (TaxValue + TollValue);
            }
            else
            {
                clsBaseInfo TaxAndTollType = _context.BaseInfos.Where(x => x.ID == item.TaxAndTollTypeId).FirstOrDefault();
                if (TaxAndTollType.Name == "%")
                    AllPrice += AllPrice * ((TaxValue + TollValue) / 100);
                else if (TaxAndTollType.Name.ToLower() == "currency")
                    AllPrice += (TaxValue + TollValue);
            }
        }
        decimal CarryPrice = item.CarryPrice != null ? item.CarryPrice.Value : 0;
        AllPrice += CarryPrice;
        return AllPrice;
    }

}
