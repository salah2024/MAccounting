using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.Common;

public class ProductModelSellFactorOperations
{
    public static decimal GetFinalPrice(IDataBaseContext _context, RequestProductModelSellFactorOperationsDto Request, bool blnIsDoneCurrencyRound, bool? blnAnswerBool)
    {
        decimal? AllPrice = 0;
        var QuestionSetting = _context.QuestionSettings.Where(x => x.Abbreviation.ToLower() == "etax" ||
                                                                   x.Abbreviation.ToLower() == "etoll").Select(QS => new QuestionSettingDto
                                                                   {
                                                                       Question = QS.Question,
                                                                       Value = QS.Settings.FirstOrDefault() != null ? QS.Settings.First().AnswerValue : 0
                                                                   }).ToList();

        //Choose type of tax and toll
        //انتخاب نوع مالیات و ارزش افزوده
        clsSetting? CTATTypeName = _context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer)
                    .FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper());

        string AnswerTypeName = "";
        if (CTATTypeName != null)
            AnswerTypeName = CTATTypeName.Answer != null ? CTATTypeName.Answer.Name : "";

        decimal? BasePrice = Request.Count * Request.SellPrice;
        AllPrice = BasePrice;

        if (blnAnswerBool != null)
        {
            ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
            if (blnAnswerBool.Value)
            {
                if (Request.Off != 0)
                {
                    if (Request.OffTypeName == "%")
                    {
                        AllPrice -= (BasePrice * Request.Off) / 100;

                        //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                        if (blnIsDoneCurrencyRound)
                        {
                            AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
                        }
                    }
                    else if (Request.OffTypeName.ToLower() == "currency")
                    {
                        AllPrice -= Request.Count * Request.Off;
                    }
                }
                else if (Request.OffOnCircular != 0)
                {
                    if (Request.OffTypeOnCircularName != null)
                    {
                        if (Request.OffTypeOnCircularName == "%")
                        {
                            decimal? dVal = Request.SellPrice * Request.Count * (Request.OffOnCircular / 100);
                            AllPrice -= Math.Round(dVal == null ? 0 : dVal.Value);

                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
                            }
                        }
                        else if (Request.OffTypeOnCircularName.ToLower() == "currency")
                        {
                            AllPrice -= Request.Count * Request.OffOnCircular;
                        }
                    }
                }

                if (Request.HasTaxAndToll == true)
                {
                    decimal? QSValues = 0;
                    foreach (var QS in QuestionSetting)
                    {
                        QSValues += QS.Value;
                    }
                    if (AnswerTypeName == "%")
                    {
                        AllPrice += AllPrice * (QSValues / 100);
                        //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                        if (blnIsDoneCurrencyRound)
                        {
                            AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
                        }
                    }
                    else if (AnswerTypeName.ToLower() == "currency")
                        AllPrice += Request.Count * QSValues;
                }
            }
            else
            {
                if (Request.HasTaxAndToll == true)
                {
                    decimal? QSValues = 0;
                    foreach (var QS in QuestionSetting)
                    {
                        QSValues += QS.Value;
                    }
                    if (AnswerTypeName == "%")
                    {
                        AllPrice += AllPrice * (QSValues / 100);
                        //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                        if (blnIsDoneCurrencyRound)
                        {
                            AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
                        }
                    }
                    else if (AnswerTypeName.ToLower() == "currency")
                        AllPrice += Request.Count * QSValues;
                }
                if (Request.Off != 0)
                {
                    if (Request.OffTypeName == "%")
                    {
                        AllPrice -= (BasePrice * Request.Off) / 100;
                        //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                        if (blnIsDoneCurrencyRound)
                        {
                            AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
                        }
                    }
                    else if (Request.OffTypeName.ToLower() == "currency")
                    {
                        AllPrice -= Request.Count * Request.Off;
                    }
                }
                else if (Request.OffOnCircular != 0)
                {
                    if (Request.OffTypeOnCircularName != null)
                    {
                        if (Request.OffTypeOnCircularName == "%")
                        {
                            decimal? dVal = Request.SellPrice * Request.Count * (Request.OffOnCircular / 100);
                            AllPrice -= Math.Round(dVal == null ? 0 : dVal.Value);
                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
                            }
                        }
                        else if (Request.OffTypeOnCircularName.ToLower() == "currency")
                        {
                            AllPrice -= Request.Count * Request.OffOnCircular;
                        }
                    }
                }
            }
        }
        return AllPrice != null ? AllPrice.Value : 0;
    }
}