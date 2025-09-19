using Accounting.Common.Constants;

namespace Accounting.Application.Services.StoreHouseReceiptSection.Common;

public static class CalculateTollAndTaxForProductModelStoreHouseReceipt
{
    public static decimal CalculateTollAndTax(CalculateTollAndTaxForProductModelStoreHouseReceiptDto Request)
    {
        decimal? TollAndTax = 0;
        decimal? Toll = Request.TollValue;
        decimal? Tax = Request.TaxValue;
        string AnswerTypeName = Request.TaxAndTollTypeName;

        decimal? BasePrice = Request.Count * Request.BuyPrice;
        decimal? AllPrice = BasePrice;

        if (Request.HasTaxAndToll == true)
        {
            decimal? QSValues = Toll + Tax;

            if (AnswerTypeName == "%")
            {
                if (Request.blnAnswerBool != null)
                {
                    ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
                    if (Request.blnAnswerBool.Value)
                    {
                        if (Request.Off != 0)
                        {
                            if (Request.OffTypeName == "%")
                                AllPrice -= (BasePrice * Request.Off) / 100;
                            else if (Request.OffTypeName.ToLower() == "currency")
                                AllPrice -= Request.Count * Request.Off;
                        }

                        if (Request.OffOnCircular != 0)
                        {
                            if (Request.OffTypeOnCircularName == "%")
                                AllPrice -= (BasePrice * Request.OffOnCircular) / 100;
                            else if (Request.OffTypeOnCircularName.ToLower() == "currency")
                                AllPrice -= Request.Count * Request.OffOnCircular;
                        }
                    }

                }
                TollAndTax = AllPrice * (QSValues / 100);
            }
            else if (AnswerTypeName.ToLower() == "currency")
                TollAndTax = Request.Count * QSValues;
        }

        return TollAndTax != null ? TollAndTax.Value : 0;
    }
}