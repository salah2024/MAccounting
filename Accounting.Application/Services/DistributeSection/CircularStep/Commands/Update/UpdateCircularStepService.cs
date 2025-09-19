using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.CircularStep.Commands.Update;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DistributeSection.CircularStep.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Commands.Update;

public class UpdateCircularStepService : IUpdateCircularStepService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly IApplicationUserManager _userManager;
    private readonly IMapper _mapper;

    public UpdateCircularStepService(
        IDataBaseContext context,
        IDateTimeService dateTimeService,
        IApplicationUserManager userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
        _now = dateTimeService.GetDateTimeNow();
    }

    /// <summary>
    /// به روز رسانی پله بخشنامه
    /// </summary>
    /// <returns></returns>
    public async Task<ResultDto> ExecuteAsync(MainUpdateCircularStepDto reqFrm)
    {
        var result = new ResultDto();

        var circularStep = await _context.CircularSteps
            .IgnoreQueryFilters()
            .Where(x => x.ID == reqFrm.CircularStepId)
            .Include(x => x.Prizes)
            .Include(x => x.Circular)
            .ThenInclude(x => x.ProductModel)
            .ThenInclude(x => x.ProductModelUnits)
            .SingleOrDefaultAsync();

        // پله بخشنامه پیدا نشد
        if (circularStep is null)
        {
            result.Message = ConstantKeys.RecordNotFound;
            return result;
        }

        // آیا نوع فروش و نوع جایزه پله بخشنامه تغییر پیدا کرده است ؟
        if (circularStep.PrizeType != reqFrm.PrizeType || circularStep.SellType != reqFrm.SellType)
        {
            var circularId = circularStep.CircularId;
            // آیا این پله تکراری است
            // آیا در بخشنامه مد نظر پله دیگری با این نوع فروش (مبنای فروش) و نوع جایزه وجود دارد ؟
            var isCircularStepDuplicate = await _context.CircularSteps
                .Where(x => x.CircularId == circularId)
                .Where(x => x.SellType == reqFrm.SellType)
                .AnyAsync(x => x.PrizeType == reqFrm.PrizeType);
            if (isCircularStepDuplicate)
            {
                // پله بخشنامه تکراری است
                result.Message = "Another circular step with this sell type and prize type is exists";
                return result;
            }
        }

        if (circularStep.IsDeleted)
        {
            result.Message = "This record is deleted";
            return result;
        }

        // تاریخ شروع و پایان هر پله باید در بازه زمانی بخشنامه اش باشد
        // تاریخ شروع آمده بزرگتر مساوی تاریخ شروع بخشنامه
        // تاریخ پایان آمده کوچکتر مساوی تاریخ پایان بخشنامه
        if (reqFrm.FromDate < circularStep.Circular.FromDate || reqFrm.ToDate > circularStep.Circular.ToDate)
        {
            result.Message = "Start date and to date must be between circular datetime range";
            return result;
        }

        var userId = _userManager.GetLoggedInUserId();

        if (reqFrm.UnitId != null)
        {
            // جستجوی واحدی که توسط ادمین وارد شده است در میان واحد های مدل محصول بخشنامه
            var unit = circularStep.Circular.ProductModel.ProductModelUnits.SingleOrDefault(x => x.UnitId == reqFrm.UnitId);

            // آیا واحد آمده یکی از واحد های مدل محصول بخشنامه است
            if (unit is null)
            {
                return result;
            }

            // واحد پیشفرض مدل محصول بخشنامه
            var productModelDefaultLevel = circularStep.Circular.ProductModel.ProductModelUnits.Single(x => x.IsDefault).Level;

            // آیا واحدی که ادمین وارد کرده برابر با یا مساوی واحد پیشفرض مدل محصول بخشنامه هست یا خیر
            // برای مثال یک مدل محصول شامل سه واحد: عدد، پکیج و کارتن است
            // حال واحد پیشفرض پکیج است و اگر ادمین واحد عدد را بفرستد چون لول عدد پایینتر از مقدار پیشفرض یعنی پکیج است پس
            // باید خطا برگشت دهیم
            if (unit.Level < productModelDefaultLevel)
            {
                return result;
            }
        }

        // اگر مقدار تخفیف وارد شده بود
        // نوع تخفیف باید یا ارز جاری سیستم باشد یا درصد
        if (reqFrm.DiscountValue != null)
        {
            // اگر درصد بود باید در بازه 0 تا 100 باشد
            if (reqFrm.DiscountTypeId == ConstantKeys.BaseInfoPercentId)
            {
                if (reqFrm.DiscountValue > 100)
                {
                    return result;
                }
            }
            // وقتی به اینجا برسیم یعنی تایپ درصد نیست پس اگر اینجا هم تایپ "ارز جاری سیستم" نباشد خطا برگشت میدهیم
            else if (reqFrm.DiscountTypeId != ConstantKeys.BaseInfoCurrentSystemCurrencyId)
            {
                return result;
            }
        }

        circularStep = _mapper.Map(reqFrm, circularStep);

        if (reqFrm is { Prizes.Count: > 0 })
        {
            var prizesIds = reqFrm.Prizes.Select(x => x.ProductModelId).ToList();

            // جایزه هایی که ارسال شده است را از پایگاه داده میخوانیم
            var prizes = _context.ProductModels
                // محصول این مدل محصول باید فعال باشد
                .Where(x => x.Product.IsActive)
                .Where(x => prizesIds.Contains(x.ID)).Select(x => new
                {
                    Id = x.ID,
                    Units = x.ProductModelUnits.Where(u => u.IsActive).Select(u => new
                    {
                        u.UnitId,
                        u.IsDefault,
                        u.Level
                    })
                }).ToList();

            // برای مثال سه محصول را به عنوان جایزه در نظر گرفته است
            // باید سه محصول هم در پایگاه داده پیدا شود
            // چرا محصولات تکراری را در شرط پایین در حذف میکنیم ؟
            // چون امکان دارد دو جایزه وجود داشته باشند که یک محصول دارند
            // مثال: جایزه ها برابر هستند با 3 کارتن خودکاار و 2 عدد خودکار
            if (reqFrm.Prizes.GroupBy(x => x.ProductModelId).Count() != prizes.Count)
            {
                return result;
            }

            foreach (var prize in reqFrm.Prizes)
            {
                // بازه زمانی جایزه باید در بازه زمانی والدش یعنی پله بخشنامه باشد
                if (prize.FromDate < reqFrm.FromDate || prize.ToDate > reqFrm.ToDate)
                {
                    result.Message = "Prize date time range must be between it's circular step date time range";
                    return result;
                }

                // تمامی واحد های محصول جایزه ای فعلی
                var productModelUnits = prizes.Single(x => x.Id == prize.ProductModelId).Units.ToList();

                // ادمین برای این مدل محصول چه واحدی را در نظر گرفته است
                // آیا واحدی که توسط ادمین در نظر گرفته شده است در داخل لیست تمامی واحد های این
                // مدل محصول وجود دارد
                var productModelUnit = productModelUnits.SingleOrDefault(x => x.UnitId == prize.UnitId);

                // برای مثال واحد های این محصول عدد پکیج و کارتن است
                // حال ادمین واحد گالن را ارسال کرده است و چون گالن یکی از واحد های این مدل محصول نیست
                // پس باید خطا برگشت دهیم
                if (productModelUnit is null)
                {
                    return result;
                }

                // این مدل محصول واحد پیشفرض‌اش چه واحدی است
                var productModelDefaultUnitLevel = productModelUnits.Single(x => x.IsDefault).Level;

                // ادمین باید برای واحد این محصول یا خود واحد پیشفرض یا بزرگتر از آن را وارد کند
                // پس برای مثال اگر سلسه مراتب واحد های یک محصول به این صورت باشد
                // عدد پکیج و کارتن
                // و واحد پیشفرض این مدل محصول پکیج باشد
                // ادمین باید برای واحد این جایزه یا پکیج را وارد کند یا بزگتر از آن را
                // و برای مثال اگر عدد را ارسال کرده باشد چون عدد کوچکتر از مقدار واحد پیشفرض این مدل محصول یعنی پکیج است
                // پس باید خطا برگشت دهیم
                if (productModelUnit.Level < productModelDefaultUnitLevel)
                {
                    return result;
                }

                // آیا جایزه ایی که آمده در میان جایزه های این پله از قبل وجود دارد ؟
                var prizeInCircularStepPrizes = circularStep.Prizes
                    .Where(x => !x.IsDeleted)
                    .Where(x => x.ProductModelId == prize.ProductModelId)
                    .SingleOrDefault(x => x.UnitId == prize.UnitId);

                // آیا جایزه تغییر کرده است ؟
                var hasPrizeChange = false;
                if (prizeInCircularStepPrizes != null)
                {
                    // ویوو مدل را به انتیتی مپ میکنیم که بفهمیم تغییری در مقدار پایگاده داده و مقدار آمده وجود دارد یا خیر ؟
                    prizeInCircularStepPrizes = _mapper.Map(prize, prizeInCircularStepPrizes);
                    var modifiedPrize = _context.ChangeTracker
                        .Entries<clsCircularStepPrize>().FirstOrDefault(x => x.State == EntityState.Modified && x.Entity.Id == prizeInCircularStepPrizes.Id);
                    if (modifiedPrize != null)
                    {
                        foreach (var propName in modifiedPrize.CurrentValues.Properties)
                        {
                            var current = modifiedPrize.CurrentValues[propName];
                            var original = modifiedPrize.OriginalValues[propName];
                            if (current?.ToString() != original?.ToString())
                            {
                                // حال که تغییری وجود دارد رکورد داخل پایگاه داده را که به روز رسانی کرده ایم
                                // به حالت اولیه برگشت میدهیم که به عنوان لاگ از آن استفاده کنیم و فقط مقدرا
                                // IsDeleted
                                // آن را ترو میکنیم
                                _context.Entry(prizeInCircularStepPrizes).State = EntityState.Detached;
                                hasPrizeChange = true;
                                prizeInCircularStepPrizes.IsDeleted = true;
                                prizeInCircularStepPrizes.DeleterId = userId;
                                prizeInCircularStepPrizes.RemoveDateTime = _now;
                                _context.CircularStepPrizes.Update(prizeInCircularStepPrizes);
                                break;
                            }
                        }
                        if (hasPrizeChange)
                        {
                            var circularStepPrizeToAdd = _mapper.Map<clsCircularStepPrize>(prize);
                            circularStepPrizeToAdd.CircularStepId = circularStep.ID;
                            circularStepPrizeToAdd.InsertDateTime = _now;
                            circularStepPrizeToAdd.CreatorId = userId;
                            _context.CircularStepPrizes.Add(circularStepPrizeToAdd);
                        }
                    }
                }
            }
        }
        // اگر جایزه ایی نیامده بود
        // باید تمامی جایزه های این پله را حذف نرم کنیم
        // این امکان هم وجود دارد که هیچ جایزه ایی از قبل وجود نداشته باشد
        else
        {
            foreach (var prize in circularStep.Prizes)
            {
                prize.IsDeleted = true;
                prize.DeleterId = userId;
                prize.RemoveDateTime = _now;
            }
        }


        // آیا پله بخشنامه تغییر کرده است ؟
        var hasCircularStepChange = false;
        var modifiedCircularStep= _context.ChangeTracker
            .Entries<clsCircularStep>()
            .FirstOrDefault(x => x.State == EntityState.Modified && x.Entity.ID == circularStep.ID);
        if (modifiedCircularStep != null)
        {
            var circularStepsProperties = new List<string>();
            foreach (var propertyInfo in reqFrm.GetType().GetProperties())
            {
                circularStepsProperties.Add(propertyInfo.Name);
            }
            foreach (var propName in modifiedCircularStep.CurrentValues.Properties)
            {
                if (circularStepsProperties.Contains(propName.Name))
                {
                    var current = modifiedCircularStep.CurrentValues[propName];
                    var original = modifiedCircularStep.OriginalValues[propName];
                    if (current?.ToString() != original?.ToString())
                    {
                        hasCircularStepChange = true;
                        break;
                    }
                }
            }
        }

        // اگر پله بخشنامه تغییر پیدا کرده بود
        // در جدول "سابقه پله بخشنامه" یک لاگ جدید ثبت میکنیم
        if (hasCircularStepChange)
        {
            circularStep.UpdateDateTime = _now;
            circularStep.UpdaterId = userId;
            var circularStepHistoryToAdd = _mapper.Map<clsCircularStepHistory>(circularStep);
            circularStepHistoryToAdd.CreatorId = userId;
            circularStepHistoryToAdd.InsertDateTime = _now;
            circularStep.Histories.Add(circularStepHistoryToAdd);
        }

        _context.CircularSteps.Update(circularStep);
        await _context.SaveChangesAsync();

        result.IsSuccess = true;
        result.Message = ConstantKeys.UpdateDoneSuccessfully;
        return result;
    }
}