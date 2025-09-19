using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Application.Services.Common.CountRelateUnitBase;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.Common;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentCircularForSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.Common;

public class SetSellFactorCircularService
{
    public async static Task<SetSellFactorCircularDto> SetSellFactorCircular(RequestSetSellFactorCircularDto request,
        IDataBaseContext _context, IDateTimeService _dateTimeService, DateTime _now, Guid _userId)
    {
        string MessageForExistPrize = "";
        GetCurrentCircularForSellFactorService getCurrentCircularForSellFactor = new GetCurrentCircularForSellFactorService(_context, _dateTimeService);
        //دریافت بخشنامه های جاری روی فاکتور

        RequestCurrentCircularForSellFactorDto requestCurrentCircularForSellFactor = new RequestCurrentCircularForSellFactorDto
        {
            FactorCount = request.FactorCount,
            FactorPrice = request.FactorPrice,
        };
        List<ResultCurrentCircularForSellFactorDto> resultCurrentPMCircularInSellFactor = await getCurrentCircularForSellFactor.GetCurrentCircularForSellFactor(requestCurrentCircularForSellFactor);

        List<PMPrizeForCircularInSellFactorDto>? lstPMPrizes = new List<PMPrizeForCircularInSellFactorDto>();
        decimal? OffOnCircular = 0;
        Guid? OffTypeOnCircularId = new Guid();
        foreach (var item in resultCurrentPMCircularInSellFactor)
        {
            //در صورتی که بخشنامه ای جهت تخفیف روی فاکتور فروش وجود داشته باشد
            //در یک زمان بایستی برای فاکتورهای فروش یک بخشنامه تخفیفی  وجود داشته باشد
            if (item.PrizeType == PrizeType.Discount)
            {
                OffOnCircular = item.DiscountValue;
                OffTypeOnCircularId = item.DiscountTypeId;
            }
            //ممکن است بخشنامه ای برای این محصول وجود داشته باشد، که محصول جایزه دهد
            else if (item.PrizeType == PrizeType.Product)
            {
                lstPMPrizes = item.lstPMPrize;
            }
        }

        if (lstPMPrizes != null)
        {
            //یافتن جایزه ها در استوک
            List<Guid> lstPMPrizeIds = lstPMPrizes.Select(x => x.ProductModelId).ToList();
            List<clsProductModelStock> lstPMSPrizes = await _context.ProductModelStocks.Where(x => lstPMPrizeIds.Contains(x.ProductModelId)).ToListAsync();

            ///یافتن جایزه های اعمال شده قبلی و حذف آنها در صورت وجود و درج جایزه های جدید
            List<clsProductModelStockGiftSellFactor> lstExistPMSGift =
                _context.ProductModelStockGiftSellFactor.Where(x => lstPMSPrizes.Select(x => x.ID).Contains(x.ProductModelStockId)).ToList();
            if (lstExistPMSGift.Count != 0)
            {
                foreach (var item in lstExistPMSGift)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = _now;
                    item.DeleterId = _userId;
                }
            }

            string MessagePMNotFound = "";
            foreach (var item in lstPMPrizes)
            {
                List<Guid> lstPMIds = new List<Guid>();
                lstPMIds.Add(item.ProductModelId);
                List<RequestForGetCountRelateUnitBase> lstCountAndUnit = new List<RequestForGetCountRelateUnitBase>();
                RequestForGetCountRelateUnitBase CountAndUnit = new RequestForGetCountRelateUnitBase
                {
                    Count = item.Count,
                    ProductUnitId = item.UnitId,
                };
                lstCountAndUnit.Add(CountAndUnit);

                //محصول جایزه در استوک
                //بنا به این که تاریخ تولید و انقضا برای محصول جایزه مشخص نشده، پس ممکن است چندین رکورد با آیدی ارسالی 
                //در استوک وجود داشته باشد که بصورت پیش فرض اولین رکورد موجودی انبار را استفاده میکنیم
                //و در صورت پیدا نشدن اولین محصول یا عدم موجودی در انبار به ترتیب سایر محصولات را نیز بررسی مینماید
                List<clsProductModelStock> lstCurrentPMS = lstPMSPrizes.Where(x => x.ProductModelId == item.ProductModelId).ToList();
                bool blnFindProductModel = false;
                foreach (var CurrentPMS in lstCurrentPMS)
                {
                    //در حالتی که جایزه را بصورت اتوماتیک اعمال نکنیم، میتوان امکان انتخاب تواریخ تولید انقضای مختلف را به کاربر داد
                    bool blnCheck = CheckPropertySubProperty.CheckProductModelPropertySubproperty
                        (CurrentPMS.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                        item.lstCircularStepPrizePropertySubProperties.Select(x => x.PropertySubPropertyId).ToList());

                    ///در صورتی که ترو باشد محصول یافته شده است و در صورت فالس بودن محصول در استوک وجود ندارد
                    if (blnCheck)
                    {
                        long AllCount = CountRelateUnitBaseService.Execute(_context, lstPMIds, lstCountAndUnit);
                        //تعداد موجودی انبار محصول جایزه کمتر از تعداد ارسالی محصول میباشد
                        if (AllCount <= CurrentPMS.StockCount)
                        {
                            clsProductModelStockGiftSellFactor productModelStockGiftSellFactor = new clsProductModelStockGiftSellFactor
                            {
                                SellFactorId = request.SellFactorId,
                                Count = AllCount,
                                ProductModelStockId = CurrentPMS.ID,
                                ParentProductModelStockId = null,
                                InsertDateTime = _now,
                                CreatorId = _userId
                            };
                            _context.ProductModelStockGiftSellFactor.Add(productModelStockGiftSellFactor);
                            blnFindProductModel = true;
                            break;
                        }
                    }
                }
                //محصول یافت نشد، یا تعداد موجودی انبار از محصول جایزه کمتر است
                if (!blnFindProductModel)
                {
                    MessagePMNotFound += item.ProductName + " , ";
                }
            }
            if (MessagePMNotFound != "")
            {
                MessageForExistPrize = ConstantKeys.ProductPrizeDoesNotExist + " , " + MessagePMNotFound;
            }
        }

        return new SetSellFactorCircularDto
        {
            MessageForExistPrize = MessageForExistPrize,
            OffOnCircular = OffOnCircular,
            OffTypeOnCircularId = OffTypeOnCircularId
        };
    }
}

