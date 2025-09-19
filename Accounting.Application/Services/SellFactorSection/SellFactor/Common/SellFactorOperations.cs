using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Common;

public class SellFactorOperations
{
    public static GetFinalPriceForSellFactor GetFinalPrice(IDataBaseContext _context, Guid SellFactorId, decimal? OffOnSellFactor, string OffOnSellFactorTypeName
        , decimal? OffSellFactorOnCircular, string OffTypeSellFactorOnCircularName, bool? blnAnswerBool, bool blnIsDoneCurrencyRound)
    {
        List<ProductModelSellFactorDto> lstProductModelSellFactor =
            _context.ProductModelStockSellFactors.Include(x => x.OffType).Include(x => x.VisitorPoorsantType)
                                            .Include(x => x.ProductModelStock)
                                            .Include(x => x.OffTypeOnCircular)
                .Where(x => x.SellFactorId == SellFactorId).AsEnumerable()
                .Select(PMSF => new ProductModelSellFactorDto
                {
                    //SellPrice = PMSF.SellPrice != 0 ? PMSF.SellPrice : PMSF.ProductModelStock.MainSellPrice,
                    SellPrice = PMSF.SellPrice,
                    HasTaxAndToll = PMSF.HasTaxAndToll,
                    Off = PMSF.Off,
                    OffTypeName = PMSF.OffType.Name,
                    OffOnCircular = PMSF.OffOnCircular,
                    OffTypeOnCircularName = PMSF.OffTypeOnCircular != null ? PMSF.OffTypeOnCircular.Name : "",
                    Count = PMSF.Count,
                    VisitorPoorsant = PMSF.VisitorPoorsant,
                    VisitorPoorsantTypeName = PMSF.VisitorPoorsantType.Name
                }).ToList();

        //var QuestionSetting = _context.QuestionSettings.Where(x => x.Abbreviation.ToLower() == "etax" ||
        //                                                           x.Abbreviation.ToLower() == "etoll").Select(QS => new QuestionSettingDto
        //                                                           {
        //                                                               Question = QS.Question,
        //                                                               Value = QS.Settings.FirstOrDefault() != null ? QS.Settings.Single().AnswerValue : 0
        //                                                           }).ToList();
        decimal? QSValues = 0;
        //foreach (var QS in QuestionSetting)
        //{
        //    QSValues += QS.Value;
        //}

        decimal? Toll = ConstantKeys.SystemToll;
        decimal? Tax = ConstantKeys.SystemTax;
        string AnswerTypeName = ConstantKeys.SystemTollAndTaxTypeName;
        QSValues = Toll + Tax;

        decimal? AllPriceAllPM = 0;

        if (blnAnswerBool != null)
        {
            ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
            if (blnAnswerBool.Value)
            {
                foreach (var item in lstProductModelSellFactor)
                {
                    decimal? AllPrice = 0;
                    AllPrice += item.Count * item.SellPrice;

                    if (item.Off != 0)
                    {
                        if (item.OffTypeName != null)
                        {
                            if (item.OffTypeName == "%")
                            {
                                decimal? dVal = item.SellPrice * item.Count * (item.Off / 100);
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    AllPrice -= Math.Round(dVal == null ? 0 : dVal.Value);
                                }
                            }
                            else if (item.OffTypeName.ToLower() == "currency")
                            {
                                AllPrice -= item.Count * item.Off;
                            }
                        }
                    }
                    else if (item.OffOnCircular != 0)
                    {
                        if (item.OffTypeOnCircularName != null)
                        {
                            if (item.OffTypeOnCircularName == "%")
                            {
                                decimal? dVal = item.SellPrice * item.Count * (item.OffOnCircular / 100);
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    AllPrice -= Math.Round(dVal == null ? 0 : dVal.Value);
                                }
                            }
                            else if (item.OffTypeOnCircularName.ToLower() == "currency")
                            {
                                AllPrice -= item.Count * item.OffOnCircular;
                            }
                        }
                    }

                    if (item.HasTaxAndToll == true)
                    {
                        if (AnswerTypeName.ToLower() == "%")
                        {
                            decimal? dVal = AllPrice * (QSValues / 100);
                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                AllPrice += Math.Round(dVal == null ? 0 : dVal.Value);
                            }
                            else
                            {
                                AllPrice += dVal == null ? 0 : dVal.Value;
                            }
                        }
                        else
                        {
                            AllPrice += item.Count * QSValues;
                        }
                    }
                    AllPriceAllPM += AllPrice;
                }
            }
            else
            {
                foreach (var item in lstProductModelSellFactor)
                {
                    decimal? AllPrice = 0;
                    AllPrice += item.Count * item.SellPrice;

                    if (item.HasTaxAndToll == true)
                    {
                        if (AnswerTypeName.ToLower() == "%")
                        {
                            decimal? dVal = AllPrice * (QSValues / 100);
                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                AllPrice += Math.Round(dVal == null ? 0 : dVal.Value);
                            }
                            else
                            {
                                AllPrice += dVal == null ? 0 : dVal.Value;
                            }
                        }
                        else
                        {
                            AllPrice += item.Count * QSValues;
                        }
                    }

                    if (item.Off != 0)
                    {
                        if (item.OffTypeName != null)
                        {
                            if (item.OffTypeName == "%")
                            {
                                decimal? dVal = item.SellPrice * item.Count * (item.Off / 100);
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    AllPrice -= Math.Round(dVal == null ? 0 : dVal.Value);
                                }
                                else
                                {
                                    AllPrice -= dVal == null ? 0 : dVal.Value;
                                }
                            }
                            else if (item.OffTypeName.ToLower() == "currency")
                            {
                                AllPrice -= item.Count * item.Off;
                            }
                        }
                    }

                    else if (item.OffOnCircular != 0)
                    {
                        if (item.OffTypeOnCircularName != null)
                        {
                            if (item.OffTypeOnCircularName == "%")
                            {
                                decimal? dVal = item.SellPrice * item.Count * (item.OffOnCircular / 100);
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    AllPrice -= Math.Round(dVal == null ? 0 : dVal.Value);
                                }
                                else
                                {
                                    AllPrice -= dVal == null ? 0 : dVal.Value;
                                }
                            }
                            else if (item.OffTypeOnCircularName.ToLower() == "currency")
                            {
                                AllPrice -= item.Count * item.OffOnCircular;
                            }
                        }
                    }

                    AllPriceAllPM += AllPrice;
                }
            }
        }

        decimal? dFinalPriceWithoutOff = AllPriceAllPM;
        if (OffOnSellFactor != 0)
        {
            if (OffOnSellFactorTypeName == "%")
            {
                decimal? dVal = AllPriceAllPM * (OffOnSellFactor / 100);
                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                if (blnIsDoneCurrencyRound)
                {
                    AllPriceAllPM -= Math.Round(dVal == null ? 0 : dVal.Value);
                }
                else
                {
                    AllPriceAllPM -= dVal == null ? 0 : dVal.Value;
                }
            }
            else if (OffOnSellFactorTypeName.ToLower() == "currency")
            {
                AllPriceAllPM -= OffOnSellFactor;
            }
        }
        else if (OffSellFactorOnCircular != 0)
        {
            if (OffTypeSellFactorOnCircularName != null)
            {
                if (OffTypeSellFactorOnCircularName == "%")
                {
                    decimal? dVal = AllPriceAllPM * (OffSellFactorOnCircular / 100);
                    //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                    if (blnIsDoneCurrencyRound)
                    {
                        AllPriceAllPM -= Math.Round(dVal == null ? 0 : dVal.Value);
                    }
                    else
                    {
                        AllPriceAllPM -= dVal == null ? 0 : dVal.Value;
                    }
                }
                else if (OffTypeSellFactorOnCircularName.ToLower() == "currency")
                {
                    AllPriceAllPM -= OffSellFactorOnCircular;
                }
            }
        }
        return new GetFinalPriceForSellFactor
        {
            FinalPriceWithOff = AllPriceAllPM,
            FinalPriceWithoutOff = dFinalPriceWithoutOff
        };
    }

    public static long GetAllCount(IDataBaseContext _context, Guid SellFactorId)
    {
        var AllPMSF = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == SellFactorId).ToList();
        long lngAllCount = 0;
        foreach (var item in AllPMSF)
        {
            lngAllCount += item.Count;
        }
        return lngAllCount;
    }
}