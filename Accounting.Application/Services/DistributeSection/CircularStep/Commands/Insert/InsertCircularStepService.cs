using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.CircularStep.Commands.Insert;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DistributeSection.CircularStep.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Commands.Insert;

public class InsertCircularStepService : IInsertCircularStepService
{
    private readonly IDataBaseContext _context;
    private readonly IApplicationUserManager _userManager;
    private readonly IMapper _mapper;
    private readonly DateTime _now;

    public InsertCircularStepService(
        IDataBaseContext context,
        IApplicationUserManager userManager,
        IMapper mapper,
        IDateTimeService dateTimeService)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
        _now = dateTimeService.GetDateTimeNow();
    }

    public async Task<ResultDto<ResultInsertCircularStepDto>> ExecuteAsync(MainInsertCircularStepDto reqFrm)
    {
        var result = new ResultDto<ResultInsertCircularStepDto>();

        var circular = await _context.Circulars
            .Where(x => x.CircularType == CircularType.Product)
            .Where(x => x.ToDate >= _now)
            .Where(x => _now >= x.FromDate)
            .Where(x => x.IsActive)
            .Where(x => x.ID == reqFrm.CircularId)
            .Select(x => new
            {
                x.FromDate,
                x.ToDate,
                ProductModelUnits = x.ProductModel.ProductModelUnits.Select(pmu => new
                {
                    pmu.UnitId,
                    pmu.Level,
                    pmu.IsDefault
                }),
                // بررسی تکراری بودن پله بخشنامه
                IsStepExists = x.CircularSteps
                    .Any(cs => !cs.IsDeleted
                               && _now >= cs.FromDate
                               && cs.ToDate >= _now
                               && cs.SellType == reqFrm.SellType
                               && cs.PrizeType == reqFrm.PrizeType)
            })
            .SingleOrDefaultAsync();

        // بخشنامه پیدا نشد
        if (circular is null || circular.IsStepExists)
        {
            return result;
        }

        // پله بخشنامه از قبل ایجاد شده است
        if (circular.IsStepExists)
        {
            return result;
        }

        // تاریخ شروع و پایان هر پله باید در بازه زمانی بخشنامه اش باشد
        // تاریخ شروع پله نباید کوچکتر از تاریخ شروع بخشنامه اش باشد
        // تاریخ پایان یک پله نباید بزرگتر از تاریخ پاین بخشنامه اش باشد
        if (reqFrm.FromDate < circular.FromDate || reqFrm.ToDate > circular.ToDate)
        {
            return result;
        }

        var userId = _userManager.GetLoggedInUserId();

        var circularStepToAdd = _mapper.Map<clsCircularStep>(reqFrm);
        circularStepToAdd.InsertDateTime = _now;
        circularStepToAdd.CreatorId = userId;

        if (reqFrm.UnitId != null)
        {
            // جستجوی واحدی که توسط ادمین وارد شده است در میان واحد های مدل محصول بخشنامه
            var unit = circular.ProductModelUnits.SingleOrDefault(x => x.UnitId == reqFrm.UnitId);

            // آیا واحد آمده یکی از واحد های مدل محصول بخشنامه است
            if (unit is null)
            {
                return result;
            }

            // واحد پیشفرض مدل محصول بخشنامه
            var productModelDefaultLevel = circular.ProductModelUnits.Single(x => x.IsDefault).Level;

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
            if (reqFrm.Prizes.Count != prizes.Count)
            {
                return result;
            }

            foreach (var prize in reqFrm.Prizes)
            {
                // بازه زمانی جایزه باید در بازه زمانی والدش یعنی پله بخشنامه باشد
                if (prize.FromDate < reqFrm.FromDate || prize.ToDate > reqFrm.ToDate)
                {
                    return result;
                }

                // تمامی واحد های محصول جایزه ای فعلی
                var productModelUnits = prizes.Single(x => x.Id == prize.ProductModelId).Units.ToList();

                // ادمین برای این مدل محصول چه واحدی را در نظر گرفته است
                // آیا واحدی که توسط ادمین در نظر گرفته شده است در داخل لیست تمامی واحد های این
                // مدل محصول وجود دارد
                var productModelUnit = productModelUnits.SingleOrDefault(x => x.UnitId == prize.UnitId);

                // برای مثال واحد های این محصول عدد، پکیج و کارتن است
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
                // عدد، پکیج و کارتن
                // و واحد پیشفرض این مدل محصول پکیج باشد
                // ادمین باید برای واحد این جایزه یا پکیج را وارد کند یا بزگتر از آن را
                // و برای مثال اگر عدد را ارسال کرده باشد چون عدد کوچکتر از مقدار واحد پیشفرض این مدل محصول یعنی پکیج است
                // پس باید خطا برگشت دهیم
                if (productModelUnit.Level < productModelDefaultUnitLevel)
                {
                    return result;
                }

                var circularStepPrizeToAdd = _mapper.Map<clsCircularStepPrize>(prize);
                circularStepPrizeToAdd.InsertDateTime = _now;
                circularStepPrizeToAdd.CreatorId = userId;

                circularStepToAdd.Prizes.Add(circularStepPrizeToAdd);
            }
        }

        _context.CircularSteps.Add(circularStepToAdd);
        await _context.SaveChangesAsync();

        result.IsSuccess = true;
        result.Message = ConstantKeys.InsertDoneSuccessfully;
        result.Data = new ResultInsertCircularStepDto
        {
            Id = circularStepToAdd.ID
        };
        return result;
    }
}