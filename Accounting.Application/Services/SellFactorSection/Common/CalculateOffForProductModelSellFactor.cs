using Accounting.Common.Constants;

namespace Accounting.Application.Services.SellFactorSection.Common;

public static class CalculateOffForProductModelSellFactor
{
    public static decimal CalculateOff(CalculateTollAndTaxForProductModelSellFactorDto Request)
    {
        decimal? Toll = ConstantKeys.SystemToll;
        decimal? Tax = ConstantKeys.SystemTax;
        string AnswerTypeName = ConstantKeys.SystemTollAndTaxTypeName;


        decimal? BasePrice = Request.Count * Request.SellPrice;
        decimal? AllPrice = BasePrice;

        if (Request.HasTaxAndToll == true)
        {
            decimal? dTaxAndToll = 0;
            if (Request.blnAnswerBool != null)
            {
                ////اگر محاسبه تخفیف بعد از اعمال مالیات باشد
                if (!Request.blnAnswerBool.Value)
                {
                    if (AnswerTypeName == "%")
                    {
                        if (Toll != null)
                            dTaxAndToll += AllPrice * (Toll.Value / 100);
                        if (Tax != null)
                            dTaxAndToll += AllPrice * (Tax.Value / 100);
                    }
                    else if (AnswerTypeName.ToLower() == "currency")
                    {
                        if (Toll != null)
                            dTaxAndToll += Request.Count * Toll.Value;
                        if (Tax != null)
                            dTaxAndToll += Request.Count * Tax.Value;
                    }
                }
            }

            AllPrice += dTaxAndToll;
        }
        decimal? OffCalculated = 0;

        if (Request.Off != 0)
        {
            if (Request.OffTypeName == "%")
                OffCalculated = (AllPrice * Request.Off) / 100;
            else if (Request.OffTypeName.ToLower() == "currency")
                OffCalculated = Request.Count * Request.Off;
        }

        return OffCalculated != null ? OffCalculated.Value : 0;
    }
}