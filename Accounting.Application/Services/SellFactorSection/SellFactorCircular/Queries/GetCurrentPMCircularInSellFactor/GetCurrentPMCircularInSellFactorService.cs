using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Application.Services.Common.CountRelateUnitBase;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Accounting.Domain.Entities.Distribute;
using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;

public class GetCurrentPMCircularInSellFactorService(IDataBaseContext context, IDateTimeService dateTimeService) : IGetCurrentPMCircularInSellFactorService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _FinancialYearId = ConstantKeys.CurrentFinancialYear.ID;
    public async Task<List<ResultCurrentPMCircularInSellFactorDto>> GetCurrentPMCircularInSellFactor(RequestCurrentPMCircularInSellFactorDto request)
    {
        clsProductModel? productModel = await _context.ProductModels.FirstOrDefaultAsync(x => x.ID == request.ProductModelId);
        List<Guid> lstProductModelId = new List<Guid>();
        lstProductModelId.Add(productModel.ID);
        List<Guid> lstProductModelCategoryIds = new List<Guid>();
        if (productModel != null)
        {
            lstProductModelCategoryIds = await _context.ProductCategories.Where(x => x.ProductId == productModel.ProductId).Select(x => x.CategoryId).ToListAsync();
        }

        //در صورتی که بخشنامه برای مدل محصول یا دسته بندی محصولات تعریف شده باشد 
        List<CurrentPMCircularInSellFactorDto> lstCircular = await
        _context.Circulars.Include(x => x.CircularSteps).ThenInclude(x => x.DiscountType)
        .Where(x => x.IsActive == true && x.FinancialYearId == _FinancialYearId)
        .Where(x => x.FromDate <= _now && x.ToDate > _now)
        .Where(x => x.ProductModelId == request.ProductModelId || lstProductModelCategoryIds.Contains(x.CategoryId.Value))
        .Where(x => x.CircularType == CircularType.Product || x.CircularType == CircularType.Category)
        .Select(x => new CurrentPMCircularInSellFactorDto
        {
            Code = x.Code,
            CircularType = x.CircularType,
            ProductModelId = x.ProductModelId,
            CategoryId = x.CategoryId,
            FromDate = x.FromDate,
            ToDate = x.ToDate,
            FinancialYearId = x.FinancialYearId,
            ReceiverId = x.ReceiverId,
            CircularSteps = x.CircularSteps.ToList(),
            lstPropertySubProperty = x.CircularPropertySubProperties.Select(x => x.ID).ToList(),
        }).ToListAsync();

        List<CurrentPMCircularInSellFactorDto> lstNewCircular = new List<CurrentPMCircularInSellFactorDto>();
        //در صورتی که لیست خصوصیات نال نباشد، بدین معنی است که بخشنامه برروی محصولی خاص تعریف شده است، و بایستی خصوصیات محصول ارسالی را نیز چک نماید
        foreach (var item in lstCircular)
        {
            //درصورتی که بخشنامه روی محصول تعریف شده باشد، بایستی پراپرتی های محصول در صورت وجود بررسی گردد
            if (item.ProductModelId != null)
            {
                //درصورتی که مقدار خصوصیات پر شده باشد، یعنی برای محصول داخل بخشنامه پراپرتی تعیین شده،
                //پس بایستی پراپرتی ارسالی با پراپرتی محصول بخشنامه چک گردد و در صورت تطابق به لیست بخشنامه ها اضافه گردد
                //و در صورتی که لیست پراپرتی ها خالی باشد، یعنی برای محصول داخل بخشنامه پراپرتی تعریف نشده، پس بخشنامه به 
                //لیست اضافه میشود
                if (request.lstPMPS != null)
                {
                    bool blnCheck = CheckPropertySubProperty.CheckProductModelPropertySubproperty(request.lstPMPS, item.lstPropertySubProperty);
                    if (blnCheck)
                    {
                        lstNewCircular.Add(item);
                    }
                }
                else
                    lstNewCircular.Add(item);
            }
            //در صورتی که بخشنامه روی دسته تعریف شده باشد، نیازی به بررسی پراپرتی نیست
            else if (item.CategoryId != null)
            {
                lstNewCircular.Add(item);
            }
        }


        List<ResultCurrentPMCircularInSellFactorDto> lstResult = new List<ResultCurrentPMCircularInSellFactorDto>();

        foreach (var item in lstNewCircular)
        {
            foreach (var Step in item.CircularSteps)
            {
                //پله یافته شده بایستی در بازه زمانی جاری باشد
                if (Step.FromDate <= _now && Step.ToDate > _now)
                {
                    //بخشنامه براساس تعداد فروش محاسبه میشود
                    if (Step.SellType == SellType.Numbers)
                    {
                        //محاسبه تعداد تا سطح اول واحد محصول
                        RequestForGetCountRelateUnitBase CountR = new RequestForGetCountRelateUnitBase
                        {
                            Count = Step.Count.Value,
                            ProductUnitId = Step.UnitId.Value
                        };
                        List<RequestForGetCountRelateUnitBase> lstCountAndProductUnit = new List<RequestForGetCountRelateUnitBase>();
                        lstCountAndProductUnit.Add(CountR);
                        long lngAllCount = CountRelateUnitBaseService.Execute(_context, lstProductModelId, lstCountAndProductUnit);

                        //در صورتی که تعداد محصول فروخته شده، بیشتر از تعداد موجود در بخشنامه باشد، محصول فروخته شده شامل بخشنامه میشود
                        if (request.ProductModelCount >= lngAllCount)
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
                                ResultCurrentPMCircularInSellFactorDto PMPrizeTypeProduct = new ResultCurrentPMCircularInSellFactorDto
                                {
                                    lstPMPrize = lstNewPMPrize
                                };
                                lstResult.Add(PMPrizeTypeProduct);
                            }
                            //جایزه تخفیف میباشد
                            else if (Step.PrizeType == PrizeType.Discount)
                            {
                                ResultCurrentPMCircularInSellFactorDto PMPrizeTypeDiscount = new ResultCurrentPMCircularInSellFactorDto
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
                                ResultCurrentPMCircularInSellFactorDto PMPrizeTypeDeadLine = new ResultCurrentPMCircularInSellFactorDto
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
                        if (request.ProductModelPrice >= Step.Price)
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
                                        lstCircularStepPrizePropertySubProperties = Prize.CircularStepPrizePropertySubProperties
                                        .Select(x => new PSForCurrentCircularForSellFactorDto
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
                                ResultCurrentPMCircularInSellFactorDto PMPrizeTypeProduct = new ResultCurrentPMCircularInSellFactorDto
                                {
                                    lstPMPrize = lstNewPMPrize
                                };
                                lstResult.Add(PMPrizeTypeProduct);
                            }
                            //جایزه تخفیف میباشد
                            else if (Step.PrizeType == PrizeType.Discount)
                            {
                                ResultCurrentPMCircularInSellFactorDto PMPrizeTypeDiscount = new ResultCurrentPMCircularInSellFactorDto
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
                                ResultCurrentPMCircularInSellFactorDto PMPrizeTypeDeadLine = new ResultCurrentPMCircularInSellFactorDto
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