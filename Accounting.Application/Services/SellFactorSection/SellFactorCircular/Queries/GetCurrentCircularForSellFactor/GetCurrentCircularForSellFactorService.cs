using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Accounting.Domain.Entities.Distribute;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentCircularForSellFactor;

public class GetCurrentCircularForSellFactorService(IDataBaseContext context, IDateTimeService dateTimeService) : IGetCurrentCircularForSellFactorService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _FinancialYearId = ConstantKeys.CurrentFinancialYear.ID;
    public async Task<List<ResultCurrentCircularForSellFactorDto>> GetCurrentCircularForSellFactor(RequestCurrentCircularForSellFactorDto request)
    {
        //در صورتی که بخشنامه برای فاکتور تعریف شده باشد 
        List<CurrentCircularForSellFactorDto> lstCircular =
            await _context.Circulars.Include(x => x.CircularSteps).ThenInclude(x => x.DiscountType)
            .Where(x => x.IsActive == true && x.FinancialYearId == _FinancialYearId)
            .Where(x => x.FromDate <= _now && x.ToDate > _now)
            .Where(x => x.CircularType == CircularType.Factor)
            .Select(x => new CurrentCircularForSellFactorDto
            {
                Code = x.Code,
                CircularType = x.CircularType,
                ProductModelId = x.ProductModelId,
                CategoryId = x.CategoryId,
                FromDate = x.FromDate,
                ToDate = x.ToDate,
                FinancialYearId = x.FinancialYearId,
                ReceiverId = x.ReceiverId,
                CircularSteps = x.CircularSteps.ToList()
            }).ToListAsync();

        List<ResultCurrentCircularForSellFactorDto> lstResult = new List<ResultCurrentCircularForSellFactorDto>();
        foreach (var item in lstCircular)
        {
            foreach (var Step in item.CircularSteps)
            {
                //پله یافته شده بایستی در بازه زمانی جاری باشد
                if (Step.FromDate <= _now && Step.ToDate > _now)
                {
                    //بخشنامه براساس تعداد فروش محاسبه میشود
                    if (Step.SellType == SellType.Numbers)
                    {
                        //در صورتی که تعداد محصول فروخته شده، بیشتر از تعداد موجود در بخشنامه باشد، محصول فروخته شده شامل بخشنامه میشود
                        //جایزه محصول میباشد
                        if (request.FactorCount >= Step.Count)
                        {
                            if (Step.PrizeType == PrizeType.Product)
                            {
                                List<clsCircularStepPrize> lstPMPrize = await _context.CircularStepPrizes.Include(x => x.Unit).Include(x => x.ProductModel).ThenInclude(x => x.Product)
                                                                              .Include(x => x.CircularStepPrizePropertySubProperties).ThenInclude(x => x.PropertySubProperty).ThenInclude(x => x.Property)
                                                                              .Include(x => x.CircularStepPrizePropertySubProperties).ThenInclude(x => x.PropertySubProperty).ThenInclude(x => x.SubProperty)
                                       .Where(x => x.FromDate <= _now && x.ToDate > _now)
                                       .Where(x => x.CircularStepId == Step.ID && x.IsActive == true).ToListAsync();
                                List<PMPrizeForCircularInSellFactorDto>? lstNewPMPrize = new List<PMPrizeForCircularInSellFactorDto>();
                                foreach (var Prize in lstPMPrize)
                                {
                                    PMPrizeForCircularInSellFactorDto PMPrizeTypeProductNumberType = new PMPrizeForCircularInSellFactorDto
                                    {
                                        ProductModelId = Prize.ProductModelId,
                                        ProductName = Prize.ProductModel.Product.Name + " - " + Prize.ProductModel.Name,
                                        Count = Prize.Count,
                                        UnitId = Prize.UnitId,
                                        UnitName = Prize.Unit.Name,
                                        lstCircularStepPrizePropertySubProperties = Prize.CircularStepPrizePropertySubProperties.Select(x => new PSForCurrentCircularForSellFactorDto
                                        {
                                            PropertySubPropertyId = x.PropertySubPropertyId,
                                            PropertyId = x.PropertySubProperty.PropertyId,
                                            SubPropertyId = x.PropertySubProperty.SubPropertyId,
                                            PropertyName = x.PropertySubProperty.Property.Name,
                                            SubPropertyName = x.PropertySubProperty.SubProperty.Name
                                        }).ToList(),
                                    };
                                    lstNewPMPrize.Add(PMPrizeTypeProductNumberType);
                                }
                                ResultCurrentCircularForSellFactorDto PMPrizeTypeProduct = new ResultCurrentCircularForSellFactorDto
                                {
                                    lstPMPrize = lstNewPMPrize
                                };
                                lstResult.Add(PMPrizeTypeProduct);
                            }
                            //جایزه تخفیف میباشد
                            else if (Step.PrizeType == PrizeType.Discount)
                            {
                                ResultCurrentCircularForSellFactorDto PMPrizeTypeDiscount = new ResultCurrentCircularForSellFactorDto
                                {
                                    PrizeType = PrizeType.Discount,
                                    DiscountTypeName = Step.DiscountType.Name,
                                    DiscountTypeId = Step.DiscountTypeId,
                                    DiscountValue = Step.DiscountValue.Value,
                                };

                                lstResult.Add(PMPrizeTypeDiscount);
                            }
                            //جایزه فرجه پرداخت میباشد 
                            else if (Step.PrizeType == PrizeType.PaymentDeadLine)
                            {
                                ResultCurrentCircularForSellFactorDto PMPrizeTypeDeadLine = new ResultCurrentCircularForSellFactorDto
                                {
                                    PaymentDeadLineDaysCount = Step.PaymentDeadLineDaysCount
                                };
                                lstResult.Add(PMPrizeTypeDeadLine);
                            }
                        }
                    }
                    //بخشنامه براساس مبلغ فروش محاسبه میشود
                    else if (Step.SellType == SellType.Price)
                    {
                        //در صورتی که مبلغ محصول فروخته شده، بیشتر از مبلغ بخشنامه باشد، محصول فروخته شده شامل بخشنامه میشود
                        if (request.FactorPrice >= Step.Price)
                        {
                            //جایزه محصول میباشد
                            if (Step.PrizeType == PrizeType.Product)
                            {
                                List<clsCircularStepPrize> lstPMPrize = await _context.CircularStepPrizes.Include(x => x.Unit).Include(x => x.ProductModel).ThenInclude(x => x.Product)
                                                                              .Include(x => x.CircularStepPrizePropertySubProperties).ThenInclude(x => x.PropertySubProperty).ThenInclude(x => x.Property)
                                                                              .Include(x => x.CircularStepPrizePropertySubProperties).ThenInclude(x => x.PropertySubProperty).ThenInclude(x => x.SubProperty)
                                      .Where(x => x.FromDate <= _now && x.ToDate > _now)
                                      .Where(x => x.CircularStepId == Step.ID && x.IsActive == true).ToListAsync();
                                List<PMPrizeForCircularInSellFactorDto>? lstNewPMPrize = new List<PMPrizeForCircularInSellFactorDto>();
                                foreach (var Prize in lstPMPrize)
                                {
                                    PMPrizeForCircularInSellFactorDto PMPrizeTypeProductPriceType = new PMPrizeForCircularInSellFactorDto
                                    {
                                        ProductModelId = Prize.ProductModelId,
                                        ProductName = Prize.ProductModel.Product.Name + " - " + Prize.ProductModel.Name,
                                        Count = Prize.Count,
                                        UnitId = Prize.UnitId,
                                        UnitName = Prize.Unit.Name,
                                        lstCircularStepPrizePropertySubProperties = Prize.CircularStepPrizePropertySubProperties.Select(x => new PSForCurrentCircularForSellFactorDto
                                        {
                                            PropertySubPropertyId = x.PropertySubPropertyId,
                                            PropertyId = x.PropertySubProperty.PropertyId,
                                            SubPropertyId = x.PropertySubProperty.SubPropertyId,
                                            PropertyName = x.PropertySubProperty.Property.Name,
                                            SubPropertyName = x.PropertySubProperty.SubProperty.Name
                                        }).ToList(),
                                    };
                                    lstNewPMPrize.Add(PMPrizeTypeProductPriceType);
                                }
                                ResultCurrentCircularForSellFactorDto PMPrizeTypeProduct = new ResultCurrentCircularForSellFactorDto
                                {
                                    lstPMPrize = lstNewPMPrize
                                };
                                lstResult.Add(PMPrizeTypeProduct);
                            }
                            //جایزه تخفیف میباشد
                            else if (Step.PrizeType == PrizeType.Discount)
                            {
                                ResultCurrentCircularForSellFactorDto PMPrizeTypeDiscount = new ResultCurrentCircularForSellFactorDto
                                {
                                    PrizeType = PrizeType.Discount,
                                    DiscountTypeName = Step.DiscountType.Name,
                                    DiscountTypeId = Step.DiscountTypeId,
                                    DiscountValue = Step.DiscountValue.Value,
                                };
                                lstResult.Add(PMPrizeTypeDiscount);
                            }
                            //جایزه فرجه پرداخت میباشد 
                            else if (Step.PrizeType == PrizeType.PaymentDeadLine)
                            {
                                ResultCurrentCircularForSellFactorDto PMPrizeTypeDeadLine = new ResultCurrentCircularForSellFactorDto
                                {
                                    PaymentDeadLineDaysCount = Step.PaymentDeadLineDaysCount
                                };
                                lstResult.Add(PMPrizeTypeDeadLine);
                            }
                        }
                    }
                }
            }
        }

        return lstResult;
    }
}