using Accounting.Common.Constants;

namespace Accounting.Application.Services.SellFactorSection.Common;

public static class CalculateTollAndTaxForProductModelSellFactor
{
    public static decimal CalculateTollAndTax(CalculateTollAndTaxForProductModelSellFactorDto Request)
    {
        decimal? TollAndTax = 0;
        //var QuestionSetting = _context.QuestionSettings.Where(x => x.Abbreviation.ToLower() == "etax" ||
        //                                                           x.Abbreviation.ToLower() == "etoll").Select(QS => new QuestionSettingDto
        //                                                           {
        //                                                               Question = QS.Question,
        //                                                               Value = QS.Settings.FirstOrDefault().AnswerValue
        //                                                           }).ToList();
        decimal? Toll = ConstantKeys.SystemToll;
        decimal? Tax = ConstantKeys.SystemTax;
        string AnswerTypeName = ConstantKeys.SystemTollAndTaxTypeName;

        //string AnswerTypeName = _context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer)
        //    .FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;


        //string? answerTypeName = _context.Settings
        //    .AsNoTracking()
        //    .Where(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATTYPE")
        //    .Select(x => x.Answer.Name)
        //    .FirstOrDefault();


        decimal? BasePrice = Request.Count * Request.SellPrice;
        decimal? AllPrice = BasePrice;

        if (Request.HasTaxAndToll == true)
        {
            decimal? QSValues = Toll + Tax;
            //foreach (var QS in QuestionSetting)
            //{
            //    QSValues += QS.Value;
            //}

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