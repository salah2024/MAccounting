using System.Globalization;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.CreateVisitorTarget;
using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Commons.Enums;
using Accounting.Domain.Entities.Target;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Commands.CreateVisitorTarget;

public class CreateVisitorTargetService : ICreateVisitorTargetService
{
    private readonly IDataBaseContext _context;
    private readonly IMapper _mapper;
    private readonly DateTime _now;
    private readonly IApplicationUserManager _userManager;
    private readonly IDateTimeService _dateTimeService;

    public CreateVisitorTargetService(
        IDataBaseContext context,
        IMapper mapper,
        IDateTimeService dateTimeService,
        IApplicationUserManager userManager)
    {
        _context = context;
        _mapper = mapper;
        _dateTimeService = dateTimeService;
        _userManager = userManager;
        _now = dateTimeService.GetDateTimeNow();
    }

    public async Task<ResultDto<ResultCreateVisitorTargetDto>> ExecuteAsync(CreateVisitorTargetFrm reqFrm)
    {
        var result = new ResultDto<ResultCreateVisitorTargetDto>();

        // ویزیتوری که قرار است برایش تارگت ایجاد شود
        var visitor = await _context.Users
            .Where(x => x.Id == reqFrm.VisitorId)
            .Select(x => new
            {
                x.IsActive
            })
            .SingleOrDefaultAsync();

        // ویزیتور یافت نشد
        if (visitor is null)
        {
            result.Message = "Visitor was not found!";
            return result;
        }

        // ویزیتور فعال نیست
        if (!visitor.IsActive)
        {
            result.Message = "Visitor is not active";
            return result;
        }

        // هیچ محصولی نباید بیشتر از یک تارگت پولی داشته باشد
        if (reqFrm.Products
                .Any(x => x.TargetDetails.Count(t => t.PriceTarget != null) > 1))
        {
            return result;
        }

        // هر محصولی که تارگت پولی دارد نباید تارگت حجمی داشته باشد
        if (reqFrm.Products.SelectMany(x => x.TargetDetails)
            .Any(x => x.PriceTarget != null && (x.UnitId != null || x.VolumeTarget != null)))
        {
            return result;
        }
        // اگر تارگت یک محصول حجمی بود باید هم "واحد" مقدار داشته باشد هم "حجم" مقدار داشته باشد
        // چطور میدانیم یک تارگت حجمی است ؟ اگر تارگت پولی آن نال باشد یعنی آن تارگت حجمی است
        if (reqFrm.Products.SelectMany(x => x.TargetDetails)
            .Any(x => x.PriceTarget == null && (x.UnitId == null || x.VolumeTarget == null)))
        {
            return result;
        }

        var year = _dateTimeService.GetDateTimeYear(_now);

        // خواندن ویزیتور تارگت از پایگاه داده که قرار است ایجاد شود
        var visitorTarget = await _context.VisitorTargets
            .IgnoreQueryFilters()
            .Include(x => x.Products)
            .SingleOrDefaultAsync(x => x.VisitorId == reqFrm.VisitorId
                                       && x.Year == year && x.Month == reqFrm.Month);

        // هیچ تارگت دیگری نباید در این بازه زمانی برای این ویزیتور از قبل تعریف شده باشد
        if (visitorTarget is { IsDeleted: false })
        {
            result.Message = $"This Target with year {year} and month {reqFrm.Month} is already defined for this visitor";
            return result;
        }

        // آیدی محصولاتی که برای آنها تارگت در نظر گرفته شده است
        var productIds = reqFrm.Products.Select(x => x.ProductModelId).ToList();
        // محصولاتی که ارسال شده است را از پایگاه داده میخوانیم
        var products = _context.ProductModels
            // محصول این مدل محصول باید فعال باشد
            .Where(x => x.Product.IsActive)
            .Where(x => productIds.Contains(x.ID)).Select(x => new
            {
                Id = x.ID,
                Units = x.ProductModelUnits.Where(u => u.IsActive).Select(u => new
                {
                    u.UnitId,
                    u.IsDefault,
                    u.Level
                })
            }).ToList();

        // برای مثال سه محصول را به عنوان تارگت در نظر گرفته است
        // باید سه محصول هم در پایگاه داده پیدا شود
        if (reqFrm.Products.Count != products.Count)
        {
            return result;
        }

        // تارگت های حجمی
        // بررسی واحد های تارگت های حجمی
        foreach (var product in reqFrm.Products.Where(x => x.TargetDetails.Any(t => t.UnitId != null)))
        {
            // تمامی واحد های محصول تارگت فعلی
            var productModelUnits = products.Single(x => x.Id == product.ProductModelId).Units.ToList();
            foreach (var targetDetail in product.TargetDetails)
            {
                // ادمین برای این مدل محصول چه واحدی را در نظر گرفته است
                // آیا واحدی که توسط ادمین در نظر گرفته شده است در داخل لیست تمامی واحد های این
                // مدل محصول وجود دارد
                var productModelUnit = productModelUnits
                    .SingleOrDefault(x => x.UnitId == targetDetail.UnitId);

                // برای مثال واحد های این محصول عدد، پکیج و کارتن است
                // حال ادمین واحد گالن را ارسال کرده است و چون گالن یکی از واحد های این مدل محصول نیست
                // پس باید خطا برگشت دهیم
                if (productModelUnit is null)
                {
                    return result;
                }

                // این "مدل محصول" واحد پیشفرض‌اش چه واحدی است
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
            }
        }

        var userId = _userManager.GetLoggedInUserId();

        // این تارگت از قبل وجود داشته و حذف شده است و ادمین الان میخواهد دوباره
        // این تارگت را ایجاد کند پس باید آن را بازیابی کنیم
        if (visitorTarget is { IsDeleted: true })
        {
            result.Data = new ResultCreateVisitorTargetDto()
            {
                Id = visitorTarget.Id
            };
            // Restore "visitor target"
            visitorTarget.IsDeleted = false;
            visitorTarget.DeleterId = null;
            visitorTarget.RemoveDateTime = null;
            visitorTarget.RestoreByUserId = userId;
            visitorTarget.RestoreDateTime = _now;

            // Add "Visitor target history"
            _context.VisitorTargetHistories.Add(new clsVisitorTargetHistory
            {
                InsertDateTime = _now,
                OperationType = HistoryOperationType.Restore,
                CreatorId = userId,
                VisitorTargetId = visitorTarget.Id
            });

            // برای مثال قبل حذف شدن این تارگت، محصول 1 و 2 و 3 در داخل این تارگت وجود داشته است
            // حال هنگام ایجاد مجدد این تارگت محصولات 1 و 2 و 4 را برای ایجاد ارسال کرده است
            // پس باید محصول 1 و 2 را بازیابی و سابقه بازیابی را هم درج کنیم
            foreach (var visitorTargetProduct in visitorTarget.Products.Where(x => productIds.Contains(x.ProductModelId)))
            {
                visitorTargetProduct.IsDeleted = false;
                visitorTargetProduct.DeleterId = null;
                visitorTargetProduct.RemoveDateTime = null;
                visitorTargetProduct.RestoreByUserId = userId;
                visitorTargetProduct.RestoreDateTime = _now;

                // Add "Visitor target product history"
                _context.VisitorTargetProductHistories.Add(new clsVisitorTargetProductHistory
                {
                    InsertDateTime = _now,
                    OperationType = HistoryOperationType.Restore,
                    CreatorId = userId,
                    VisitorTargetProductId = visitorTargetProduct.Id
                });
            }

            // آیدی محصولاتی که از قبل برای این تارگت وجود داشتند
            var currentTargetProductIdsDefinedBefore = visitorTarget.Products.Select(x => x.ProductModelId).ToList();
            // و محصول 4 را که جدید است اضافه کنیم
            var a = reqFrm.Products.ExceptBy(currentTargetProductIdsDefinedBefore, x => x.ProductModelId).ToList();
            foreach (var visitorTargetProduct in reqFrm.Products.ExceptBy(currentTargetProductIdsDefinedBefore, x => x.ProductModelId))
            {
                var visitorTargetProductToAdd = _mapper.Map<clsVisitorTargetProduct>(visitorTargetProduct);
                visitorTargetProductToAdd.InsertDateTime = _now;
                visitorTargetProductToAdd.CreatorId = userId;
                _context.VisitorTargetProductHistories.Add(new clsVisitorTargetProductHistory
                {
                    CreatorId = userId,
                    OperationType = HistoryOperationType.Create,
                    InsertDateTime = _now
                });
            }
        }
        // برای بار اول این تارگت ایجاد میشود
        else
        {
            var visitorTargetToAdd = _mapper.Map<clsVisitorTarget>(reqFrm);
            result.Data = new ResultCreateVisitorTargetDto()
            {
                Id = visitorTargetToAdd.Id
            };
            visitorTargetToAdd.FinancialYearId = ConstantKeys.CurrentFinancialYear.ID;
            // تعداد روز های ماه
            var monthDays = _dateTimeService.GetMonthDays(year, reqFrm.Month);

            visitorTargetToAdd.StartDate = CreateDateTime(year, reqFrm.Month, 1, false);
            visitorTargetToAdd.EndDate = CreateDateTime(year, reqFrm.Month, monthDays, true);

            visitorTargetToAdd.Year = year;

            // تاریخ شروع و پایان یک تارگت باید در بازه زمانی سال مالی جاری باشد
            if (visitorTargetToAdd.StartDate < ConstantKeys.CurrentFinancialYear.FromDate
                || visitorTargetToAdd.EndDate > ConstantKeys.CurrentFinancialYear.ToDate)
            {
                result.Message = "The entered date times is out of current financial year date time range";
                return result;
            }

            // Set `UserId` and `InsertDateTime` for all added objects
            visitorTargetToAdd.CreatorId = userId;
            visitorTargetToAdd.InsertDateTime = _now;
            foreach (var visitorTargetProduct in visitorTargetToAdd.Products)
            {
                visitorTargetProduct.CreatorId = userId;
                visitorTargetProduct.InsertDateTime = _now;
                foreach (var visitorTargetDetail in visitorTargetProduct.TargetDetails)
                {
                    visitorTargetDetail.CreatorId = userId;
                    visitorTargetDetail.InsertDateTime = _now;
                }
            }

            // Add visitor target history
            visitorTargetToAdd.Histories.Add(new clsVisitorTargetHistory
            {
                CreatorId = userId,
                InsertDateTime = _now,
                OperationType = HistoryOperationType.Create
            });

            // Add visitor target product histories
            foreach (var visitorTargetProduct in visitorTargetToAdd.Products)
            {
                var visitorTargetProductToAdd = new clsVisitorTargetProductHistory
                {
                    OperationType = HistoryOperationType.Create,
                    CreatorId = userId,
                    InsertDateTime = _now
                };
                visitorTargetProduct.Histories.Add(visitorTargetProductToAdd);
            }

            _context.VisitorTargets.Add(visitorTargetToAdd);
        }

        await _context.SaveChangesAsync();

        result.Message = ConstantKeys.InsertDoneSuccessfully;
        result.IsSuccess = true;
        return result;
    }

    /// <summary>
    /// ایجاد تاریخ
    /// </summary>
    /// <param name="year">سال</param>
    /// <param name="month">ماه</param>
    /// <param name="day">روز</param>
    /// <param name="lastTimeOfDay">آیا آخرین زمان روز را محاسبه کند</param>
    /// <returns></returns>
    DateTime CreateDateTime(int year, byte month, int day, bool lastTimeOfDay)
    {
        DateTime result;

        // تاریخ شمسی
        if (ConstantKeys.DefaultSystemCalendarName == "Solar calendar")
        {
            result = new DateTime(year, month, day, new PersianCalendar());
        }
        // تاریخ میلادی
        else
        {
            result = new DateTime(year, month, day);
        }
        return lastTimeOfDay
            ? result.AddDays(1).AddTicks(-1)
            : result;
    }
}