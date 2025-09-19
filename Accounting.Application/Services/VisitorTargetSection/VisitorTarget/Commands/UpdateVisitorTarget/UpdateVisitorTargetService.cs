using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.UpdateVisitorTarget;
using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Commons.Enums;
using Accounting.Domain.Entities.Target;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Commands.UpdateVisitorTarget;

public class UpdateVisitorTargetService : IUpdateVisitorTargetService
{
    private readonly IDataBaseContext _context;
    private readonly IMapper _mapper;
    private readonly DateTime _now;
    private readonly IApplicationUserManager _userManager;

    public UpdateVisitorTargetService(
        IDataBaseContext context,
        IMapper mapper,
        IDateTimeService dateTimeService,
        IApplicationUserManager userManager)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _now = dateTimeService.GetDateTimeNow();
    }

    public async Task<ResultDto> ExecuteAsync(UpdateVisitorTargetFrm reqFrm)
    {
        var result = new ResultDto();

        // خواندن ویزیتور تارگت از پایگاه داده که قرار است ویرایش شود
        var visitorTargetToUpdate = await _context.VisitorTargets
            .IgnoreQueryFilters()
            .Include(x => x.Products)
            .ThenInclude(x => x.TargetDetails)
            .SingleOrDefaultAsync(x => x.Id == reqFrm.VisitorTargetId);

        // تارگت جهت ویرایش یافت نشد
        if (visitorTargetToUpdate is null)
        {
            result.Message = ConstantKeys.RecordNotFound;
            return result;
        }

        // تارگت پیشتر حذف شده است
        if (visitorTargetToUpdate.IsDeleted)
        {
            result.Message = ConstantKeys.RecordHasAlreadyDeleted;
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

        // آیدی محصولاتی که ادمین برای این تارگت ارسال کرده است
        var productIdsToUpdate = reqFrm.Products.Select(x => x.ProductModelId).ToList();

        // محصولاتی که باید حذف شوند
        // برای مثال این تارگت محصول 1 و 2 را داشته است الان ادمین فقط محصول 1 را فرستاده است
        // پس باید محصول 2 را از لیست محصولات این تارگت حذف کنیم و در داخل سابقه نیز آن مورد را ثبت کنیم
        // این مقایسه باید در میان محصولات حذف نشده صورت گیرد
        foreach (var visitorTargetProduct in visitorTargetToUpdate.Products.Where(x => !x.IsDeleted)
                     .ExceptBy(productIdsToUpdate, x => x.ProductModelId))
        {
            // حذف نرم محصول تارگت
            visitorTargetProduct.IsDeleted = true;
            visitorTargetProduct.DeleterId = userId;
            visitorTargetProduct.RemoveDateTime = _now;

            // افزودن سابقه برای محصول تارگت
            _context.VisitorTargetProductHistories.Add(new clsVisitorTargetProductHistory()
            {
                InsertDateTime = _now,
                CreatorId = userId,
                OperationType = HistoryOperationType.Delete,
                VisitorTargetProductId = visitorTargetProduct.Id
            });

            // حذف جزییات این محصول
            foreach (var visitorTargetDetail in visitorTargetProduct.TargetDetails)
            {
                visitorTargetDetail.IsDeleted = true;
                visitorTargetDetail.RemoveDateTime = _now;
                visitorTargetDetail.DeleterId = userId;
            }
        }

        // محصولاتی که باید اضافه شوند
        // برای مثال محصولات این تارگت 1 و 2 هستند
        // ادمین محصول 1 و 2 و 3 را میفرستد
        // حال باید محصول 3 را اضافه کنیم
        // این جستجو باید در میان محصولات حذف نشده صورت پذیرد
        // امکان دارد که محصول 3 از قبل برای این تارگت وجود داشته باشد فقط اینکه حذف شده باشد
        // پس باید آنرا بازیابی کنیم

        var visitorTargetToUpdateProductIds = visitorTargetToUpdate.Products
            .Where(x => !x.IsDeleted)
            .Select(x => x.ProductModelId)
            .ToList();
        foreach (var visitorTargetProduct in reqFrm.Products.ExceptBy(visitorTargetToUpdateProductIds, x => x.ProductModelId))
        {
            // این یک محصول جدید است
            // یا این محصول جدید از قبل در بخش حذف شده های این تارگت وجود دارد و آن را بازیابی میکنیم
            // و یا اینکه یک رکورد جدید اضافه میکنیم
            var currentVisitorTargetProduct = visitorTargetToUpdate.Products.SingleOrDefault(x => x.ProductModelId == visitorTargetProduct.ProductModelId);
            // این محصول از قبل برای این تارگت به صورت حذف شده وجود دارد و باید آن را بازیابی کنیم
            if (currentVisitorTargetProduct != null)
            {
                // Set "restore" fields and clear "delete" fields
                currentVisitorTargetProduct.RestoreByUserId = userId;
                currentVisitorTargetProduct.RestoreDateTime = _now;
                currentVisitorTargetProduct.IsDeleted = false;
                currentVisitorTargetProduct.DeleterId = null;
                currentVisitorTargetProduct.RemoveDateTime = null;
                // Add visitor target product history
                currentVisitorTargetProduct.Histories.Add(new clsVisitorTargetProductHistory()
                {
                    CreatorId = userId,
                    InsertDateTime = _now,
                    OperationType = HistoryOperationType.Restore
                });
                // Add visitor target details
                foreach (var visitorTargetDetail in visitorTargetProduct.TargetDetails)
                {
                    var visitorTargetDetailToAdd = _mapper.Map<clsVisitorTargetProductDetail>(visitorTargetDetail);
                    visitorTargetDetailToAdd.CreatorId = userId;
                    visitorTargetDetailToAdd.InsertDateTime = _now;
                    currentVisitorTargetProduct.TargetDetails.Add(visitorTargetDetailToAdd);
                }
            }
            // محصول را برای بار اول به این تارگت اضافه میکنیم
            else
            {
                var visitorTargetProductToAdd = _mapper.Map<clsVisitorTargetProduct>(visitorTargetProduct);
                visitorTargetProductToAdd.CreatorId = userId;
                visitorTargetProductToAdd.InsertDateTime = _now;

                // Add visitor target product history
                visitorTargetProductToAdd.Histories.Add(new clsVisitorTargetProductHistory()
                {
                    InsertDateTime = _now,
                    OperationType = HistoryOperationType.Create,
                    CreatorId = userId
                });

                // ست کردن فیلد های "ایجاد رکورد" برای جزییات تارگت
                foreach (var visitorTargetDetail in visitorTargetProductToAdd.TargetDetails)
                {
                    visitorTargetDetail.InsertDateTime = _now;
                    visitorTargetDetail.CreatorId = userId;
                }
                visitorTargetToUpdate.Products.Add(visitorTargetProductToAdd);
            }
        }

        // محصولاتی که تغییر نداشته اند
        // از قبل محصول 1 و 2 را داشته است
        // الان نیز محصولات 1 و 2 از سمت کلاینت آمده اند
        // باید تغییرات جزییات را تشخیص دهیم
        // در صورت تغییر "جزییات یک محصول" کل جزییات را حذف و از نو اضافه میکنیم

        // مصحولات مشترک بین تارگت سرور و تارگت کلاینت
        var commonProducts = visitorTargetToUpdate.Products.Where(x => !x.IsDeleted)
            .IntersectBy(visitorTargetToUpdateProductIds, x => x.ProductModelId).ToList();
        foreach (var visitorTargetProduct in commonProducts)
        {
            // آیا جزییات تارگت فعلی (تارگت داخل فور ایچ) تغییر داشته اند ؟
            var hasTargetDetailsChange = false;

            // اگر جزییات یک محصول ان مورد باشد و هنگام ویرایش "تعداد" این جزییات تغییر کند یعنی جزییات تغییر یافته است
            if (visitorTargetProduct.TargetDetails.Count(x => !x.IsDeleted) != reqFrm.Products.Single(x => x.ProductModelId == visitorTargetProduct.ProductModelId).TargetDetails.Count)
            {
                hasTargetDetailsChange = true;
            }
            else
            {
                // خواندن تمامی جزییات تارگت فعلی
                foreach (var targetDetail in visitorTargetProduct.TargetDetails.Where(x => !x.IsDeleted))
                {
                    // آیا این تارگت عینا در داخل تارگت هایی که از طرف کلاینت آمده وجود دارد یا خیر ؟
                    if (reqFrm.Products.Single(x => x.ProductModelId == visitorTargetProduct.ProductModelId)
                            .TargetDetails.Count(x =>
                                x.UnitId == targetDetail.UnitId && x.VolumeTarget == targetDetail.VolumeTarget &&
                                x.PriceTarget == targetDetail.PriceTarget) == 0)
                    {
                        // اگر این تارگت پیدا نشد یعنی از طرف کلاینت تغییر ایجاد شده است
                        hasTargetDetailsChange = true;
                        break;
                    }
                }
            }
            // اگر جزییات یک تارگت تغییر داشته باشند تمامی جزییات را حذف و از نو اضافه میکنیم
            if (hasTargetDetailsChange)
            {
                // حذف کردن جزییات
                foreach (var targetDetail in visitorTargetProduct.TargetDetails.Where(x => !x.IsDeleted))
                {
                    targetDetail.IsDeleted = true;
                    targetDetail.RemoveDateTime = _now;
                    targetDetail.DeleterId = userId;
                }

                // افزودن مجدد جزییات
                foreach (var targetDetail in reqFrm.Products.Single(x => x.ProductModelId == visitorTargetProduct.ProductModelId).TargetDetails)
                {
                    var targetDetailToAdd = _mapper.Map<clsVisitorTargetProductDetail>(targetDetail);
                    targetDetailToAdd.InsertDateTime = _now;
                    targetDetailToAdd.CreatorId = userId;
                    targetDetailToAdd.VisitorTargetProductId = visitorTargetProduct.Id;
                    _context.VisitorTargetProductDetails.Add(targetDetailToAdd);
                }
            }
        }

        await _context.SaveChangesAsync();

        result.Message = ConstantKeys.UpdateDoneSuccessfully;
        result.IsSuccess = true;
        return result;
    }
}