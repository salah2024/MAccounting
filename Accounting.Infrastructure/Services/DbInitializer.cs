using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.DependencyInjection;
using Accounting.Common.Dto.Settings;
using Accounting.Common.Securities;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.UserManager;
using Accounting.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Accounting.Infrastructure.Services;

public class DbInitializer : IDbInitializer
{
    private readonly SiteSettings _siteSettings;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDataBaseContext _context;
    private readonly IApplicationRoleManager _applicationRoleManager;
    private readonly IApplicationUserManager _applicationUserManager;

    private readonly Guid _debtorId = Guid.Parse("f1832413-0f01-4077-9b5f-bd6834c01170");
    private readonly Guid _creditorId = Guid.Parse("cf7828b1-439c-4ec9-ad3b-11001524aa90");
    private readonly Guid _neutralId = Guid.Parse("10702c85-4806-4d71-8ff8-fc33eebef9fb");
    private readonly Guid _iranId = Guid.Parse("7e9af7d5-1520-440e-b21a-5e8ad61c88c1");
    private readonly Guid _englishLanguageId = Guid.Parse("0062a43c-93e9-408e-9f11-c4b45143730c");
    private readonly Guid _farsiLanguageId = Guid.Parse("6f72faf8-0f50-4c8b-980b-c35998e37fda");
    private readonly Guid _kurdiLanguageId = Guid.Parse("fc93d04d-d2cf-492a-be0d-4c85ef012f90");
    private readonly Guid CCDCId = Guid.Parse("A81E5E86-F1C5-4180-84E0-8A7A8F801BEB");
    private readonly Guid ETollId = Guid.Parse("F60F78BF-9C3D-4807-9AC8-A0FFC6A8BA3E");
    private readonly Guid ETaxId = Guid.Parse("337ED15F-E9E2-4D66-9A38-D528FB846F45");
    private readonly Guid NUMId = Guid.Parse("c19180f9-8cf8-4888-bed4-e2c29241d11b");
    private readonly Guid PercentId = Guid.Parse("6B11F8A9-C4F9-4199-9088-22C560390556");
    private readonly Guid AdminId = Guid.Parse("E69C674D-91F2-4C64-7541-E1D0C067BAA4");
    private readonly Guid ParentIdUserGroupId = Guid.Parse("F11C674D-21F4-7C94-0541-A1C3C063AAA5");
    private readonly Guid WorkFlowId = Guid.Parse("c20594d2-4ddc-4ee9-98c8-5d5947974965");
    private readonly DateTime _now = DateTime.Now;

    public DbInitializer(
        IOptionsMonitor<SiteSettings> siteSettings,
        IServiceScopeFactory scopeFactory, IDataBaseContext context,
        IApplicationRoleManager applicationRoleManager,
        IApplicationUserManager applicationUserManager)
    {
        _scopeFactory = scopeFactory;
        _context = context;
        _applicationRoleManager = applicationRoleManager;
        _applicationUserManager = applicationUserManager;
        _siteSettings = siteSettings.CurrentValue;
    }

    public void Initialize()
    {
        _scopeFactory.RunScopedService<DataBaseContext>(context =>
        {
            context.Database.Migrate();
        });
    }

    public void SeedData()
    {
        _scopeFactory.RunScopedService<IDbInitializer>(dbInitializer =>
        {
            dbInitializer.SeedTasks().GetAwaiter().GetResult();
            dbInitializer.SeedBaseInfoType().GetAwaiter().GetResult();
            //dbInitializer.SeedAccountingHead().GetAwaiter().GetResult();
            dbInitializer.SeedQuestionSettings().GetAwaiter().GetResult();
            dbInitializer.SeedSettings().GetAwaiter().GetResult();
            dbInitializer.SeedProvinceAndCity().GetAwaiter().GetResult();
            dbInitializer.SeedRoles().GetAwaiter().GetResult();
            dbInitializer.SeedUsers().GetAwaiter().GetResult();
            dbInitializer.SeedFinancialYears().GetAwaiter().GetResult();
            dbInitializer.SeedUserGroup().GetAwaiter().GetResult();
        });
    }

    public async Task SeedTasks()
    {
        if (!await _context.Tasks.AnyAsync())
        {
            _context.Tasks.Add(new clsTask()
            {
                Name = "AllTask",
                Description = "همه وظایف"
            });
            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedBaseInfoType()
    {
        if (!await _context.BaseInfoTypes.AnyAsync())
        {
            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "Nature",
                Description = "ماهیت",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        ID = _debtorId,
                        Name = "Debtor",
                        Description = "بدهکار",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        ID = _creditorId,
                        Name = "Creditor",
                        Description = "بستانکار",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        ID = _neutralId,
                        Name = "Neutral",
                        Description = "خنثی",
                        Order = 3
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "DocumentType",
                Description = "نوع سند",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Normal",
                        Description = "عادی",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Referred",
                        Description = "حواله",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Opening",
                        Description = "افتتاحیه",
                        Order = 3
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "Brand",
                Description = "برند",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "برند ۱",
                        Description = "برند ۱",
                        Order = 1
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "ChequeType",
                Description = "نوع چک",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "صیادی",
                        Description = "صیادی",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "قدیم",
                        Description = "قدیم",
                        Order = 2
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "MenuUseType",
                Description = "نوع استفاده منو",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Category",
                        Description = "دسته بندی",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Product",
                        Description = "محصول",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "PageForAdv",
                        Description = "صفحه برای تبلیغ",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Nothing",
                        Description = "هیچ",
                        Order = 4
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "AccountingHeadRequiredDetailed",
                Description = "تفصیلی سرفصل حساب ها",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Color",
                        Description = "رنگ",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Properties",
                        Description = "خصوصیات",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Size",
                        Description = "اندازه",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Weight",
                        Description = "وزن",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "Storehouse",
                        Description = "انبار",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        Name = "ProductModelStock",
                        Description = "محصول",
                        Order = 6
                    },
                    new clsBaseInfo()
                    {
                        Name = "ProductModelStockCount",
                        Description = "تعداد محصول",
                        Order = 7
                    },
                    new clsBaseInfo()
                    {
                        Name = "AccountNumber",
                        Description = "شماره حساب",
                        Order = 8
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "ChequePaperStatus",
                Description = "وضعیت چک",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "NotIssued",
                        Description = "صادر نشده",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Issued",
                        Description = "صادر شده",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Passed",
                        Description = "پاس شده",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Returned",
                        Description = "برگشتی",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "Cancellation",
                        Description = "ابطالی",
                        Order = 5
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "StoreTabsContentType",
                Description = "نوع محتوای تب های فروشگاه",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Tab1",
                        Description = "محصولات منتخب",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Tab2",
                        Description = "تخفیف خورده",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Tab3",
                        Description = "پر بازدید",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "BestSelling_Tab1",
                        Description = "پرفروش ترین محصولات - تب 1",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "BestSelling_Tab2",
                        Description = "پرفروش ترین محصولات - تب 2",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        Name = "BestSelling_Tab3",
                        Description = "پرفروش ترین محصولات - تب 3",
                        Order = 6
                    },
                    new clsBaseInfo()
                    {
                        Name = "BestSelling_Tab4",
                        Description = "پرفروش ترین محصولات - تب 4",
                        Order = 7
                    },
                    new clsBaseInfo()
                    {
                        Name = "Off_Right",
                        Description = "محصولات دارای تخفیف ویژه به مدت محدود - راست",
                        Order = 8
                    },
                    new clsBaseInfo()
                    {
                        Name = "Off_Left",
                        Description = "محصولات دارای تخفیف ویژه به مدت محدود - چپ",
                        Order = 9
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "MediaType",
                Description = "نوع رسانه",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Photo",
                        Description = "عکس",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Video",
                        Description = "ویدیو",
                        Order = 2
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "NatureTypeForFunctionsType",
                Description = "نوع ماهیت متدها،Insert,Update,Delete,...",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Select",
                        Description = "انتخاب",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Insert",
                        Description = "درج",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Update",
                        Description = "ویرایش",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Delete",
                        Description = "حذف",
                        Order = 4
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "ProductModelOffUseFor",
                Description = "تخفیف مدل محصول استفاده برای",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Store",
                        Description = "فروشگاه",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "InnerSystem",
                        Description = "سیستم داخلی",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "AllSystem",
                        Description = "کل سیستم",
                        Order = 3
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "AccountType",
                Description = "نوع حساب بانکی",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Continued",
                        Description = "جاری",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "loan",
                        Description = "قرض الحسنه",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "long time",
                        Description = "بلند مدت",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "short time",
                        Description = "کوتاه مدت",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "saving",
                        Description = "پس انداز",
                        Order = 5
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "PricingType",
                Description = "روش قیمت گذاری",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Manual",
                        Description = "دستی"
                    },
                    new clsBaseInfo()
                    {
                        Name = "FIFO",
                        Description = "fifo",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "LIFO",
                        Description = "lifo",
                        Order = 2
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "OwnershipType",
                Description = "نوع مالکیت",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Owner",
                        Description = "ملکی",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Rental",
                        Description = "استیجاری",
                        Order = 2
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "ProductUnit",
                Description = "واحدهای اندازه گیری",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "number",
                        Description = "عدد",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "gram",
                        Description = "گرم",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Meter",
                        Description = "متر",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "kilogram",
                        Description = "کیلوگرم",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "Package",
                        Description = "بسته",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        Name = "Carton",
                        Description = "کارتن",
                        Order = 6
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "AccountingType",
                Description = "نحوه حسابداری",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Periodic",
                        Description = "ادواری",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Continual",
                        Description = "دائمی",
                        Order = 2
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "RangesSellPrice",
                Description = "قیمت فروش محدوده ها",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Country",
                        Description = "کشور",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Province",
                        Description = "استان",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "City",
                        Description = "شهر",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Area",
                        Description = "ناحیه",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "Route",
                        Description = "مسیر",
                        Order = 5
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "CarryPriceType",
                Description = "نحوه سند شدن هزینه حمل",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Divide between products",
                        Description = "همراه با کالا سند شود",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "be calculated separately",
                        Description = "بصورت جدا سند گردد",
                        Order = 1
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "GeneratePasswordForNewUserType",
                Description = "نحوه تولید رمز عبور کاربر ثبت نام شده",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Definition",
                        Description = "قابل تعریف",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "RandomAndSendSms",
                        Description = "ایجاد بصورت Random و ارسال توسط SMS",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "MobileNum",
                        Description = "شماره موبایل",
                        Order = 3
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "StorehouseReceiptPayingType",
                Description = "نحوه تسویه رسید انبار (فاکتور خرید)",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Creditor",
                        Description = "بستانکاری",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Cash",
                        Description = "نقدی",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Cheque",
                        Description = "چک",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Pos",
                        Description = "کارت خوان",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "CartToCart",
                        Description = "کارت به کارت",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        Name = "Mixed",
                        Description = "ترکیبی",
                        Order = 6
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "SocialNumberType",
                Description = "نوع شماره فضای مجازی",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        ID= Guid.Parse("18668553-9728-45ab-8929-b5e3fb5cb8f2"),
                        Name = "TelegramNumber",
                        Description = "تلگرام (شماره)",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        ID= Guid.Parse("18668553-9728-45ab-8929-b5e3fb5cb8f3"),
                        Name = "TelegramId",
                        Description = "تلگرام (آیدی)",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        ID= Guid.Parse("18668553-9728-45ab-8929-b5e3fb5cb8f4"),
                        Name = "TelegramChannel",
                        Description = "تلگرام (کانال)",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        ID= Guid.Parse("18668553-9728-45ab-8929-b5e3fb5cb8f5"),
                        Name = "TelegramGroup",
                        Description = "تلگرام (گروه)",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("d99b54c6-41e5-4775-804d-400c87b8e685"),
                        Name = "WhatsAppNumber",
                        Description = "واتس‌اپ (شماره)",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("d99b54c6-41e5-4775-804d-400c87b8e686"),
                        Name = "WhatsAppId",
                        Description = "واتس‌اپ (آیدی)",
                        Order = 6
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("d99b54c6-41e5-4775-804d-400c87b8e687"),
                        Name = "WhatsAppChannel",
                        Description = "واتس‌اپ (کانال)",
                        Order = 7
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("d99b54c6-41e5-4775-804d-400c87b8e688"),
                        Name = "WhatsAppGroup",
                        Description = "واتس‌اپ (گروه)",
                        Order = 8
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("f6ca0bd8-d5e4-4c6c-a56f-f1d55387bf1e"),
                        Name = "Viber",
                        Description = "وایبر",
                        Order = 9
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("f6ca0bd8-d5e4-4c6c-a56f-f1d55387bf10"),
                        Name = "instagram",
                        Description = "اینستاگرام",
                        Order = 10
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("f6ca0bd8-d5e4-4c6c-a56f-f1d55387bf11"),
                        Name = "facebook",
                        Description = "فیس‌بوک",
                        Order = 11
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("f6ca0bd8-d5e4-4c6c-a56f-f1d55387bf12"),
                        Name = "x",
                        Description = "ایکس",
                        Order = 12
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("f6ca0bd8-d5e4-4c6c-a56f-f1d55387bf13"),
                        Name = "youtube",
                        Description = "یوتیوب",
                        Order = 13
                    },
                    new clsBaseInfo()
                    {
                        ID = Guid.Parse("f6ca0bd8-d5e4-4c6c-a56f-f1d55387bf14"),
                        Name = "aparat",
                        Description = "آپارات",
                        Order = 14
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "Language",
                Description = "زبان",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        ID=_farsiLanguageId,
                        Name = "fa-IR",
                        Description = "Farsi",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        ID = _englishLanguageId,
                        Name = "en-US",
                        Description = "English",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        ID=_kurdiLanguageId,
                        Name = "ku-IR",
                        Description = "Kurdi",
                        Order = 3
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "SellFactorPayingType",
                Description = "نحوه تسویه فاکتور فروش",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Debtor",
                        Description = "بدهکاری",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Cash",
                        Description = "نقدی",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Cheque",
                        Description = "چک",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Pos",
                        Description = "کارت خوان",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "CartToCart",
                        Description = "کارت به کارت",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        Name = "Online",
                        Description = "پرداخت اینترنتی",
                        Order = 6
                    },
                    new clsBaseInfo()
                    {
                        Name = "Mixed",
                        Description = "ترکیبی",
                        Order = 7
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "ToolsOnForm",
                Description = "ابزارهای رو فرم همانند Button,Table",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Button",
                        Description = "دکمه",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Table",
                        Description = "جدول",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "ListBox",
                        Description = "لیست باکس",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "ComboBox",
                        Description = "کومبو باکس",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "CheckBox",
                        Description = "چک باکس",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        Name = "RadioButton",
                        Description = "دکمه رادیویی",
                        Order = 6
                    },
                    new clsBaseInfo()
                    {
                        Name = "TextBox",
                        Description = "تکست باکس",
                        Order = 7
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "CommissionOffTabletShow",
                Description = "commissionofftabletshow",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Commission",
                        Description = "کمسیون",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Off",
                        Description = "تخفیف",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "TabletShow",
                        Description = "نمایش در تبلت",
                        Order = 3
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "DefaultPasswordForNewUser",
                Description = "پیش فرض رمزعبور کاربر جدید",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "RandomAndSendSMS",
                        Description = "تصادفی و ارسال توسط پیامک",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Definition",
                        Description = "تعریفی",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "MobileNum",
                        Description = "شماره موبایل",
                        Order = 3
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "ValueType",
                Description = "نوع مقادیر",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Currency",
                        Description = "ارز",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        ID = PercentId,
                        Name = "%",
                        Description = "درصد",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        ID=NUMId,
                        Name = "Num",
                        Description = "عدد",
                        Order = 3
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "CurrencyOrPercentType",
                Description = "نوع ارز یا درصد",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Currency",
                        Description = "ارز",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "%",
                        Description = "درصد",
                        Order = 2
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "PostInPlaceType",
                Description = "سمت در محل کار",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Seller",
                        Description = "فروشنده",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "WarehouseKeeper",
                        Description = "انبار دار",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Accountant",
                        Description = "حسابدار",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Partner",
                        Description = "شریک",
                        Order = 4
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "StoreHouseReceiptType",
                Description = "نوع رسید انبار (فاکتور خرید)",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Normal",
                        Description = "معمولی",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "The balance of the first period",
                        Description = "موجودی اول دوره",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Trust from a colleague",
                        Description = "امانی از همکار",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "trust purchase",
                        Description = "خرید امانی",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "asset",
                        Description = "اموال",
                        Order = 5
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "SellFactorType",
                Description = "نوع فاکتور فروش",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Normal",
                        Description = "معمولی",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Domestic consumption",
                        Description = "مصرف داخلی",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "Trust from a colleague",
                        Description = "امانی از همکار",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "trust to representative",
                        Description = "امانی به نماینده",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "trust sale",
                        Description = "فروش امانی",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        Name = "asset",
                        Description = "اموال",
                        Order = 6
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                ID = WorkFlowId,
                Name = "WorkFlow",
                Description = "گردش کار",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "BuyFactor-StorehouseReceipt",
                        Description = "فاکتور خرید - حواله انبار",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "SellFactor",
                        Description = "فاکتور فروش",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "ReturnBack-SellFactor",
                        Description = "برگشت از فروش",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "SellFactorStore",
                        Description = "فاکتور فروش - فروشگاه",
                        Order = 4
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "CurrencyType",
                Description = "نوع ارز",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "Rial",
                        Description = "ریال",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Dinar",
                        Description = "دینار",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "$",
                        Description = "دلار",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "Euro",
                        Description = "یورو",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "Pond",
                        Description = "پوند",
                        Order = 5
                    },
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "SourceRequest",
                Description = "منبع درخواست",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "InnerWebSite",
                        Description = "داخلی",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "Tablet",
                        Description = "تبلت",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "StoreWebSite",
                        Description = "وبسایت فروشگاهی",
                        Order = 3
                    }
                }
            });
            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "CustomerPlaceClass",
                Description = "کلاس محل کار مشتری",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "APlus",
                        Description = "-",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "A",
                        Description = "-",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "B",
                        Description = "-",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "C",
                        Description = "-",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "D",
                        Description = "-",
                        Order = 5
                    }
                }
            });

            _context.BaseInfoTypes.Add(new clsBaseInfoType
            {
                Name = "AutoDocumentingType",
                Description = "نوع سند زنی اتوماتیک",
                BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "CashBoxToBank",
                        Description = "صندوق به بانک",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "ReceiveFromAccount",
                        Description = "دریافت از طرف حساب",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "ReceiveFromBank",
                        Description = "دریافت از بانک",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "PaymentToAccount",
                        Description = "پرداخت به طرف حساب",
                        Order = 4
                    },
                    new clsBaseInfo()
                    {
                        Name = "PaymentPay",
                        Description = "پرداخت هزینه",
                        Order = 5
                    },
                    new clsBaseInfo()
                    {
                        Name = "RecieveIncome",
                        Description = "دریافت درآمد",
                        Order = 6
                    },
                    new clsBaseInfo()
                    {
                        Name = "SelectionOfAccountParties",
                        Description = "انتخاب طرفین حساب",
                        Order = 7
                    }
                }
            });

            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedAccountingHead()
    {
        if (!await _context.AccountingHeads.AnyAsync())
        {
            _context.AccountingHeads.AddRange(
                new clsAccountingHead
                {
                    Name = "asset",
                    Code = "01",
                    Color = "#ffffff",
                    IsAlways = true,
                    Description = "دارایی",
                    Nature = _debtorId,
                    QuickCode = "0",
                    IsActive = true,
                    IsCommercial = false,
                    IsDeleted = false,
                    IsHasActionToChild = false,
                    IsHasChild = true,
                    IsPerson = false,
                    UseBuyAndSell = true,
                    ParentId = null
                },
                new clsAccountingHead
                {
                    Name = "debt",
                    Code = "02",
                    Color = "#ffffff",
                    IsAlways = true,
                    Description = "بدهی",
                    Nature = _creditorId,
                    QuickCode = "0",
                    IsActive = true,
                    IsCommercial = false,
                    IsDeleted = false,
                    IsHasActionToChild = false,
                    IsHasChild = true,
                    IsPerson = false,
                    UseBuyAndSell = true,
                    ParentId = null
                },
                new clsAccountingHead
                {
                    Name = "capital",
                    Code = "03",
                    Color = "#ffffff",
                    IsAlways = true,
                    Description = "سرمایه",
                    Nature = _creditorId,
                    QuickCode = "0",
                    IsActive = true,
                    IsCommercial = false,
                    IsDeleted = false,
                    IsHasActionToChild = false,
                    IsHasChild = true,
                    IsPerson = false,
                    UseBuyAndSell = true,
                    ParentId = null
                },
                new clsAccountingHead
                {
                    Name = "Cost",
                    Code = "04",
                    Color = "#ffffff",
                    IsAlways = false,
                    Description = "هزینه",
                    Nature = _debtorId,
                    QuickCode = "0",
                    IsActive = true,
                    IsCommercial = false,
                    IsDeleted = false,
                    IsHasActionToChild = false,
                    IsHasChild = true,
                    IsPerson = false,
                    UseBuyAndSell = true,
                    ParentId = null
                },
                new clsAccountingHead()
                {
                    Name = "Income",
                    Code = "05",
                    Color = "#ffffff",
                    IsAlways = false,
                    Description = "درآمد",
                    Nature = _creditorId,
                    QuickCode = "0",
                    IsActive = true,
                    IsCommercial = false,
                    IsDeleted = false,
                    IsHasActionToChild = false,
                    IsHasChild = true,
                    IsPerson = false,
                    UseBuyAndSell = true,
                    ParentId = null
                }
            );
            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedQuestionSettings()
    {
        if (!await _context.QuestionSettings.AnyAsync())
        {
            _context.QuestionSettings.AddRange(
                    new clsQuestionSetting
                    {
                        Question = "Choose the accounting method",
                        Description = "نحوه حسابداری را انتخاب نمایید",
                        CorrespondingInBaseInfoType = "AccountingType",
                        ObjectShowTypeName = "Select",
                        Abbreviation = "AT",
                        Order = 1
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the product pricing method",
                        Description = "شیوه قیمت گذاری محصولات را انتخاب نمایید",
                        CorrespondingInBaseInfoType = "PricingType",
                        ObjectShowTypeName = "Select",
                        Abbreviation = "CPPM",
                        Order = 2
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the current currency of the system",
                        Description = "ارز جاری سیستم را انتخاب نمایید",
                        CorrespondingInBaseInfoType = "CurrencyType",
                        ObjectShowTypeName = "Select",
                        Abbreviation = "CCCS",
                        Order = 3
                    },
                    new clsQuestionSetting
                    {
                        Question = "Input and output documents are registered automatically",
                        Description = "اسناد ورودی و خروجی بصورت اتوماتیک ثبت گردد",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "IODRA",
                        Order = 4
                    },
                    new clsQuestionSetting
                    {
                        ID = ETollId,
                        Question = "Enter the toll",
                        Description = "میزان عوارض را وارد نمایید",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "number",
                        Abbreviation = "EToll",
                        Order = 5
                    },
                    new clsQuestionSetting
                    {
                        ID = ETaxId,
                        Question = "Enter the tax",
                        Description = "میزان مالیات را وارد نمایید",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "number",
                        Abbreviation = "ETax",
                        Order = 6
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose type of tax and toll",
                        Description = "انتخاب نوع مالیات و ارزش افزوده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "Select",
                        Abbreviation = "CTATType",
                        Order = 7
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Debtor",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRD",
                        Order = 8
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Creditor - No Paid",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بستانکار - پرداخت نشده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRCNP",
                        Order = 9
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Debtor - Paid - Cashing Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت نقدی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRDPCashT",
                        Order = 10
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Creditor - Paid - Cashing Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت نقدی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRCPCashT",
                        Order = 11
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Debtor - Paid - Chqueing Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت چک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRDPChequeT",
                        Order = 12
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Creditor - Paid - Chqueing Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت چک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRCPChequeT",
                        Order = 13
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Debtor - Paid - Posing Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت کارتخوان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRDPPosT",
                        Order = 14
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Creditor - Paid - Posing Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت کارتخوان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRCPPosT",
                        Order = 15
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Debtor - Paid - Sending Card Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت کارت به کارت",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRDPSendCT",
                        Order = 16
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Creditor - Paid - Sending Card Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت کارت به کارت",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRCPSendCT",
                        Order = 17
                    },
                    ///هزینه حمل رسید انبار بایستی برای خریدار و فروشنده متفاوت باشد
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - CarryPrice - Creditor - Buyer",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - هزینه حمل - طرف بستانکار - خریدار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSHCPCB",
                        Order = 18
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - CarryPrice - Creditor - Seller",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - هزینه حمل - طرف بستانکار - فروشنده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSHCPCS",
                        Order = 18
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - CarryPrice - Debtor - Buyer",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - هزینه حمل - طرف بدهکار - خریدار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSHCPDB",
                        Order = 19
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - CarryPrice - Debtor - Seller",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - هزینه حمل - طرف بدهکار - فروشنده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSHCPDS",
                        Order = 19
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - OffOnFactor - Creditor",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - تخفیف روی فاکتور - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSHONC",
                        Order = 20
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - OffOnFactor - Debtor",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - تخفیف روی فاکتور - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSHOND",
                        Order = 20
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Debtor - Paid - Mixed Type",
                        Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت ترکیبی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRDPMixedT",
                        Order = 21
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFD",
                        Order = 22
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Creditor - No Paid",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت نشده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCNP",
                        Order = 23
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor - Paid - Cashing Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت نقدی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFDPCashT",
                        Order = 24
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Creditor - Paid - Cashing Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت نقدی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCPCashT",
                        Order = 25
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor - Paid - Chequeing Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت چک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFDPChequeT",
                        Order = 26
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Creditor - Paid - Chequeing Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت چک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCPChequeT",
                        Order = 27
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor - Paid - Posing Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت کارتخوان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFDPPosT",
                        Order = 28
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Creditor - Paid - Posing Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت کارتخوان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCPPosT",
                        Order = 29
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor - Paid - Sending Card Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت کارت به کارت",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFDPSendCT",
                        Order = 30
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Creditor - Paid - Sending Card Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت کارت به کارت",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCPSendCT",
                        Order = 31
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - CarryPrice - Creditor",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - هزینه حمل - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCPC",
                        Order = 32
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - CarryPrice - Debtor",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - هزینه حمل - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCPD",
                        Order = 33
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - OffOnFactor - Debtor",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - تخفیف روی فاکتور - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFOND",
                        Order = 34
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Creditor - Paid - Mixed Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت ترکیبی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCPMixedT",
                        Order = 35
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - TaxAndToll - Debtor",
                        Description = "انتخاب سرفصل حسابها - مالیات بر ارزش افزوده - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHTATD",
                        Order = 36
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - TaxAndToll - Debtor",
                        Description = "انتخاب سرفصل حسابها - مالیات بر ارزش افزوده - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHTATC",
                        Order = 37
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the Carry Price Type",
                        Description = "نحوه سند شدن هزینه حمل را انتخاب نمایید",
                        CorrespondingInBaseInfoType = "CarryPriceType",
                        ObjectShowTypeName = "Select",
                        Abbreviation = "CCPT",
                        Order = 38
                    },
                    new clsQuestionSetting
                    {
                        Question = "Generate Password For New User Type",
                        Description = "نحوه تولید رمز عبور کاربر ثبت نام شده",
                        CorrespondingInBaseInfoType = "GeneratePasswordForNewUserType",
                        ObjectShowTypeName = "Select",
                        Abbreviation = "GPFNUT",
                        Order = 39
                    },
                    new clsQuestionSetting
                    {
                        Question = "Default Password For New User",
                        Description = "پیش فرض رمزعبور کاربر جدید",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "Text",
                        Abbreviation = "DPFNU",
                        Order = 40
                    },
                    new clsQuestionSetting
                    {
                        Question = "Default System Language",
                        Description = "پیش فرض زبان سیستم",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "Select",
                        Abbreviation = "DSL",
                        Order = 41
                    },
                    new clsQuestionSetting
                    {
                        Question = "Enter DateTime Out Of Financial Year",
                        Description = "آیا بتوان تاریخی را وارد کرد که خارج از بازه زمانی سال مالی جاری باشد",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "EDOOFY",
                        Order = 42,
                        Settings = new List<clsSetting>()
                        {
                            new clsSetting()
                            {
                                FromDate = _now,
                                InsertDateTime = _now,
                                IsActive = true
                            }
                        }
                    },
                    new clsQuestionSetting
                    {
                        Question = "Current Currency Has Decimal",
                        Description = "آیا ارز جاری سیستم اعشار دارد یا خیر ؟",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "CCHD",
                        Order = 43,
                        Settings = new List<clsSetting>()
                        {
                            new clsSetting()
                            {
                                FromDate = _now,
                                InsertDateTime = _now,
                                IsActive = true,
                                AnswerBool = false
                            }
                        }
                    },
                    new clsQuestionSetting
                    {
                        ID = CCDCId,
                        Question = "Current Currency Decimal Count",
                        Description = "ارز جاری سیستم اگر اعشار داشت چند رقم اعشار میتواند داشته باشد ؟",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "number",
                        Abbreviation = "CCDC",
                        Order = 43,
                        InsertDateTime = _now
                    },
                    new clsQuestionSetting
                    {
                        Question = "Default system calendar name",
                        Description = "نوع تقویم پیشفرض سیستم",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "text",
                        Abbreviation = "DSCN",
                        Order = 44,
                        Settings = new List<clsSetting>()
                        {
                            new clsSetting()
                            {
                                FromDate = _now,
                                InsertDateTime = _now,
                                IsActive = true,
                                AnswerValueText = "Solar calendar"
                            }
                        }
                    },
                    new clsQuestionSetting
                    {
                        Question = "Current App Version",
                        Description = "ورژن جاری موبایل",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "Text",
                        Abbreviation = "APPV",
                        Order = 45,
                        Settings = new List<clsSetting>()
                        {
                            new clsSetting()
                            {
                                FromDate = _now,
                                InsertDateTime = _now,
                                IsActive = true,
                                AnswerValueText = "1.0.0"
                            }
                        }
                    },
                    new clsQuestionSetting
                    {
                        Question = "Is Mobile App Accessible?",
                        Description = "آیا اپلیکیشن موبایل قابل دسترسی است؟",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "AppAccess",
                        Order = 46,
                        Settings = new List<clsSetting>()
                        {
                            new clsSetting()
                            {
                                FromDate = _now,
                                InsertDateTime = _now,
                                IsActive = true,
                                AnswerBool = true
                            }
                        }
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Select AccountingHead - CashBox",
                        Description = "سند اتوماتیک - انتخاب سرفصل صندوق",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadAll",
                        Abbreviation = "AutoDocBox",
                        Order = 47
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Select AccountingHead - Bank",
                        Description = "سند اتوماتیک - انتخاب سرفصل بانک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadAll",
                        Abbreviation = "AutoDocBank",
                        Order = 48
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Select AccountingHead - Pay",
                        Description = "سند اتوماتیک - انتخاب سرفصل هزینه",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadAll",
                        Abbreviation = "AutoDocPay",
                        Order = 49
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Select AccountingHead - Income",
                        Description = "سند اتوماتیک - انتخاب سرفصل درآمد",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadAll",
                        Abbreviation = "AutoDocIncome",
                        Order = 50
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Choose the AccountingHead - BankFee",
                        Description = "سند اتوماتیک - انتخاب سرفصل حسابها - هزینه کارمزد بانک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "BankFee",
                        Order = 51
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Choose the AccountingHead - DocTaken - Debtor",
                        Description = "سند اتوماتیک - انتخاب سرفصل حسابها - اسناد دریافتنی - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "DocTaken",
                        Order = 52
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Choose the AccountingHead - DocPayable - Creditor",
                        Description = "سند اتوماتیک - انتخاب سرفصل حسابها - اسناد پرداختنی - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "DocPayable",
                        Order = 53
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Choose the AccountingHead - OffPrice - Debtor",
                        Description = "سند اتوماتیک - انتخاب سرفصل حسابها - هزینه تخفیفات - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "OffPriceD",
                        Order = 54
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Choose the AccountingHead - OffPrice - Creditor",
                        Description = "سند اتوماتیک - انتخاب سرفصل حسابها - هزینه تخفیفات - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "OffPriceC",
                        Order = 55
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Choose the AccountingHead - TradeDebtors - Debtor",
                        Description = "سند اتوماتیک - انتخاب سرفصل حسابها - بدهکاران تجاری - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "TradeDebtors",
                        Order = 56
                    },
                    new clsQuestionSetting
                    {
                        Question = "AutoDocumenting - Choose the AccountingHead - TradeCreditors - Creditor",
                        Description = "سند اتوماتیک - انتخاب سرفصل حسابها - بستانکاران تجاری - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "TradeCreditors",
                        Order = 57
                    },
                    new clsQuestionSetting
                    {
                        Question = "Automatic document registration with desired document number",
                        Description = "ثبت سند اتوماتیک با شماره سند دلخواه",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "AutoDocDNum",
                        Order = 58
                    },
                    new clsQuestionSetting
                    {
                        Question = "allow adding sub Document to documents assocciated with Factor",
                        Description = "اجازه افزودن زیرسند به سندهای مرتبط شده با فاکتور",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "AllowAddingSDToD",
                        Order = 59
                    }
                    ,
                    new clsQuestionSetting
                    {
                        Question = "allow add image to customerInfo in application",
                        Description = "اجازه افزودن عکس مشتریان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "AllowAItCiIA",
                        Order = 60
                    },
                    new clsQuestionSetting
                    {
                        Question = "allow add video to customerInfo in application",
                        Description = "اجازه افزودن فیلم مشتریان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "AllowAVtCiIA",
                        Order = 61
                    },
                    new clsQuestionSetting
                    {
                        Question = "allow add video to customerInfo in application",
                        Description = "اجازه افزودن فیلم مشتریان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "AllowAVtCiIA",
                        Order = 62
                    },
                    new clsQuestionSetting
                    {
                        Question = "permission for negative sell?",
                        Description = "اجازه فروش منفی باشد؟",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "NegativeSell",
                        Order = 63
                    },
                    new clsQuestionSetting
                    {
                        Question = "Default system start day of week",
                        //شنبه برابر عدد 1 است
                        Description = "شماره اولین روز هفته جاری",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "text",
                        Abbreviation = "DSSDOW",
                        Order = 64,
                        Settings = new List<clsSetting>()
                        {
                            new clsSetting()
                            {
                                FromDate = _now,
                                InsertDateTime = _now,
                                IsActive = true,
                                AnswerValueText = "1"
                            }
                        }
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellBack - Debtor",
                        Description = "انتخاب سرفصل حسابها - برگشت از فروش - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSBD",
                        Order = 65
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellBack - Creditor",
                        Description = "انتخاب سرفصل حسابها - برگشت از فروش - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSBC",
                        Order = 66
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor - Paid - Online",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت آنلاین",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFDPON",
                        Order = 67
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - BuyBack - Debtor",
                        Description = "انتخاب سرفصل حسابها - برگشت از خرید - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHBBD",
                        Order = 68
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - BuyBack - Creditor",
                        Description = "انتخاب سرفصل حسابها - برگشت از خرید - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHBBC",
                        Order = 69
                    },
                    new clsQuestionSetting
                    {
                        Question = "Outgoing remittance start number",
                        Description = "شماره شروع حواله خروج",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "number",
                        Abbreviation = "ORSN",
                        Order = 70,
                        Settings = new List<clsSetting>()
                        {
                            new clsSetting()
                            {
                                FromDate = _now,
                                InsertDateTime = _now,
                                IsActive = true,
                                AnswerValue = 10000
                            }
                        }
                    },


                    ////انتخاب گروهی از سرفصل ها که در فاکتورهای خرید و فروش فقط آن گروه در دراپ داون مربوطه لود گردد
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Creditor - No Paid",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت نشده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadAll",
                        Abbreviation = "CAHSFCNPALL",
                        Order = 71
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Debtor",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFDALL",
                        Order = 72
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Debtor - Paid - Cashing Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت نقدی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFDPCashTALL",
                        Order = 73
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Creditor - Paid - Cashing Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت نقدی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFCPCashTALL",
                        Order = 74
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Debtor - Paid - Chequeing Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت چک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFDPChequeTALL",
                        Order = 75
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Creditor - Paid - Chequeing Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت چک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFCPChequeTALL",
                        Order = 76
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Debtor - Paid - Posing Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت کارتخوان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFDPPosTALL",
                        Order = 77
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Creditor - Paid - Posing Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت کارتخوان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFCPPosTALL",
                        Order = 78
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Debtor - Paid - Sending Card Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت کارت به کارت",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFDPSendCTALL",
                        Order = 79
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Creditor - Paid - Sending Card Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت کارت به کارت",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFCPSendCTALL",
                        Order = 80
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Creditor - Paid - Mixed Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت ترکیبی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSFCPMixedTALL",
                        Order = 81
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Creditor - The total price of the sold item",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بستانکار - بهای تمام شده کالای فروش رفته",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCTPSI",
                        Order = 82
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor - The total price of the sold item",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار - بهای تمام شده کالای فروش رفته",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFDTPSI",
                        Order = 83
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor - VisitorPoorsant",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار - پورسانت ویزیتور",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFDVP",
                        Order = 84
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Creditor - VisitorPoorsant",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بستانکار - پورسانت ویزیتور",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFCVP",
                        Order = 85
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Creditor - Storehouse Stock",
                        Description = "انتخاب سرفصل حسابها - فاکتور خرید - طرف بستانکار - موجودی انبار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRCSS",
                        Order = 86
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept - Debtor - Supplier",
                        Description = "انتخاب سرفصل حسابها - فاکتور خرید - طرف بدهکار - تامین کننده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRDSP",
                        Order = 87
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - OffOnFactor - Creditor",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - تخفیف روی فاکتور - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFONC",
                        Order = 88
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Debtor - Paid - Cashing Type",
                        Description = "انتخاب دسته سرفصل حسابها - حواله انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت نقدی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRDPCashTALL",
                        Order = 89
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - SellFactor - Creditor - Paid - Cashing Type",
                        Description = "انتخاب دسته سرفصل حسابها - حواله انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت نقدی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRCPCashTALL",
                        Order = 90
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Debtor - Paid - Chequeing Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بدهکار - پرداخت شده - نحوه پرداخت چک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRDPChequeTALL",
                        Order = 91
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Creditor - Paid - Chequeing Type",
                        Description = "انتخاب دسته سرفصل حسابها - فاکتور فروش - طرف بستانکار - پرداخت شده - نحوه پرداخت چک",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRCPChequeTALL",
                        Order = 92
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Debtor - Paid - Posing Type",
                        Description = "انتخاب دسته سرفصل حسابها - حواله انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت کارتخوان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRDPPosTALL",
                        Order = 93
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Creditor - Paid - Posing Type",
                        Description = "انتخاب دسته سرفصل حسابها - حواله انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت کارتخوان",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRCPPosTALL",
                        Order = 94
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Debtor - Paid - Sending Card Type",
                        Description = "انتخاب دسته سرفصل حسابها - حواله انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت کارت به کارت",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRDPSendCTALL",
                        Order = 95
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Creditor - Paid - Sending Card Type",
                        Description = "انتخاب دسته سرفصل حسابها - حواله انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت کارت به کارت",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRCPSendCTALL",
                        Order = 96
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Creditor - Paid - Mixed Type",
                        Description = "انتخاب دسته سرفصل حسابها - حواله انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت ترکیبی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRCPMixedTALL",
                        Order = 97
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - Creditor - Paid - Mixed Type",
                        Description = "انتخاب دسته سرفصل حسابها - حواله انبار - طرف بستانکار - پرداخت شده - نحوه پرداخت ترکیبی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSRCPMixedTALL",
                        Order = 97
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - CarryPrice - Creditor - Buyer",
                        Description = "انتخاب دسته سرفصل حسابها - رسید انبار - هزینه حمل - طرف بستانکار - خریدار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSHCPCBALL",
                        Order = 98
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead Group - StorehouseReciept - CarryPrice - Creditor - Seller",
                        Description = "انتخاب دسته سرفصل حسابها - رسید انبار - هزینه حمل - طرف بستانکار - فروشنده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHeadALL",
                        Abbreviation = "CAHSHCPCSALL",
                        Order = 99
                    },
                    new clsQuestionSetting
                    {
                        Question = "Should the tax calculation on the Factor be after applying discount?",
                        Description = "محاسبه مالیات در فاکتور، بعد از اعمال تخفیف باشد؟",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "bool",
                        Abbreviation = "TCFAD",
                        Order = 100
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor - Debtor - WasteStoreHouse",
                        Description = "انتخاب سرفصل حسابها - فاکتور فروش - طرف بدهکار - انبار ضایعات",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFDWSH",
                        Order = 101
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor Return - Debtor",
                        Description = "انتخاب سرفصل حسابها - فاکتور برگشت از فروش - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFRD",
                        Order = 102
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor Return - Creditor",
                        Description = "انتخاب سرفصل حسابها - فاکتور برگشت از فروش - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFRC",
                        Order = 103
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - SellFactor Return - Debtor - Mixed Type",
                        Description = "انتخاب سرفصل حسابها - فاکتور برگشت از فروش - طرف بدهکار - نحوه پرداخت ترکیبی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSFRDMixedT",
                        Order = 104
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept Retrun - Creditor",
                        Description = "انتخاب سرفصل حسابها - برگشت از خرید - طرف بستانکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRRC",
                        Order = 105
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept Retrun - Debtor",
                        Description = "انتخاب سرفصل حسابها - برگشت از خرید - طرف بدهکار",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRRD",
                        Order = 106
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - StorehouseReciept Return - Creditor - Mixed Type",
                        Description = "انتخاب سرفصل حسابها - برگشت از خرید - طرف بستانکار - نحوه پرداخت ترکیبی",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSRRCPMixedT",
                        Order = 107
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - System Default - Commercial Creditor",
                        Description = "انتخاب سرفصل حسابها - پیش فرض سیستم - بستانکاران تجاری",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSDCC",
                        Order = 108
                    },
                    new clsQuestionSetting
                    {
                        Question = "Choose the AccountingHead - System Default - Commercial Debtor",
                        Description = "انتخاب سرفصل حسابها - پیش فرض سیستم - بدهکاران تجاری",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "SelectAccountingHead",
                        Abbreviation = "CAHSDCD",
                        Order = 109
                    },
                    new clsQuestionSetting
                    {
                        Question = "Profit rate percentage of the purchased product",
                        Description = "درصد نرخ سود محصول خریداری شده",
                        CorrespondingInBaseInfoType = null,
                        ObjectShowTypeName = "number",
                        Abbreviation = "PRPOPP",
                        Order = 110,
                        Settings = new List<clsSetting>()
                        {
                            new clsSetting()
                            {
                                FromDate = _now,
                                InsertDateTime = _now,
                                IsActive = true,
                                AnswerValue = 13
                            }
                        }
                    });
            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedUserGroup()
    {
        if (!await _context.UserGroups.AnyAsync())
        {
            _context.UserGroups.AddRange(
                new clsUserGroup
                {
                    ID = ParentIdUserGroupId,
                    Name = "کاربران",
                    Color = "",
                    Description = "Users",
                    ParentId = null
                }, new clsUserGroup
                {
                    Name = "مشتریان",
                    Color = "",
                    Description = "Customers",
                    ParentId = ParentIdUserGroupId
                });
            await _context.SaveChangesAsync();
        }
    }
    public async Task SeedSettings()
    {
        if (!await _context.Settings.AnyAsync())
        {
            _context.Settings.AddRange(
                    new clsSetting
                    {
                        ///تنظیمات ارز جاری سیستم اگر اعشار داشت چند رقم اعشار میتواند داشته باشد
                        QuestionId = CCDCId,
                        AnswerValueText = "",
                        AnswerValue = 2,
                        AnswerValueTypeId = NUMId,
                        AnswerInBaseInfoId = null,
                        AnswerBool = null,
                        IsActive = true,
                        FromDate = DateTime.Now,
                        ToDate = null,
                        InsertDateTime = DateTime.Now,
                        IsDeleted = false
                    },
                    new clsSetting
                    {
                        QuestionId = ETollId,
                        AnswerValueText = "",
                        AnswerValue = 4,
                        AnswerValueTypeId = PercentId,
                        AnswerInBaseInfoId = null,
                        AnswerBool = null,
                        IsActive = true,
                        FromDate = DateTime.Now,
                        ToDate = null,
                        InsertDateTime = DateTime.Now,
                        IsDeleted = false
                    },
                    new clsSetting
                    {
                        QuestionId = ETaxId,
                        AnswerValueText = "",
                        AnswerValue = 6,
                        AnswerValueTypeId = PercentId,
                        AnswerInBaseInfoId = null,
                        AnswerBool = null,
                        IsActive = true,
                        FromDate = DateTime.Now,
                        ToDate = null,
                        InsertDateTime = DateTime.Now,
                        IsDeleted = false
                    });
            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedProvinceAndCity()
    {
        if (!await _context.ProvinceCities.AnyAsync())
        {
            _context.ProvinceCities.AddRange(
                new clsProvinceCity
                {
                    ID = _iranId,
                    Name = "Iran",
                    Des = string.Empty,
                    Priority = 1,
                    IsDeleted = false,
                },
                new clsProvinceCity
                {
                    Name = "Iraq",
                    Des = string.Empty,
                    Priority = 2,
                    IsDeleted = false,
                }
                );

            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedUsers()
    {
        if (!await _context.Users.AnyAsync())
        {
            var userToAdd = new clsUserInfo()
            {
                Id = AdminId,
                FirstName = "Admin",
                LastName = "Admin",
                UserName = "Admin",
                LanguageId = _englishLanguageId,
                NationalityId = _iranId,
                Gender = true,
                Email = Guid.NewGuid().ToString("N") + "@test.com",
                UserIdentity = new clsUserIdentity()
                {
                    UserName = "Admin",
                    Password = HashEncode.HashPassword("1234")
                }
            };
            var adminUserResult = await _applicationUserManager.CreateAsync(userToAdd, "1234");
            if (!adminUserResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create admin user");
            }
            await _context.SaveChangesAsync();

            //await _applicationUserManager.AddToRoleAsync(userToAdd, "AdminSystem");
            //await _applicationUserManager.AddToRoleAsync(userToAdd, "Visitor");
            //await _context.SaveChangesAsync();
        }
    }

    public async Task SeedRoles()
    {
        if (!await _context.Roles.AnyAsync())
        {
            var adminRoleToAdd = new clsRole()
            {
                Name = "AdminSystem",
                Description = "مدیر سیستم",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "AdminSystem",
                        Description = "System admin",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var adminRoleResult = await _applicationRoleManager.CreateAsync(adminRoleToAdd);
            if (!adminRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create admin role!");
            }

            clsUserInRole userInRole = new clsUserInRole()
            {
                RoleId = adminRoleToAdd.Id,
                UserId = AdminId
            };
            await _context.UserInRoles.AddAsync(userInRole);
            var visitorRoleToAdd = new clsRole()
            {
                Name = "Visitor",
                Description = "ویزیتور",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "Visitor",
                        Description = "Visitor",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var visitorRoleResult = await _applicationRoleManager.CreateAsync(visitorRoleToAdd);
            if (!visitorRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create visitor role!");
            }

            var customerRoleToAdd = new clsRole()
            {
                Name = "Customer",
                Description = "مشتری",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "Customer",
                        Description = "Customer",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var customerRoleResult = await _applicationRoleManager.CreateAsync(customerRoleToAdd);
            if (!customerRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create customer role!");
            }

            var DISTRIBUTORRoleToAdd = new clsRole()
            {
                Name = "DISTRIBUTOR",
                Description = "پخش کننده",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "DISTRIBUTOR",
                        Description = "DISTRIBUTOR",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var DISTRIBUTORRoleResult = await _applicationRoleManager.CreateAsync(DISTRIBUTORRoleToAdd);
            if (!DISTRIBUTORRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create DISTRIBUTOR role!");
            }


            var EMPLOYEERoleToAdd = new clsRole()
            {
                Name = "EMPLOYEE",
                Description = "کارمند",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "EMPLOYEE",
                        Description = "EMPLOYEE",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var EMPLOYEERoleResult = await _applicationRoleManager.CreateAsync(EMPLOYEERoleToAdd);
            if (!EMPLOYEERoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create EMPLOYEE role!");
            }

            var MANAGERRoleToAdd = new clsRole()
            {
                Name = "MANAGER",
                Description = "مدیر",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "MANAGER",
                        Description = "MANAGER",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var MANAGERRoleResult = await _applicationRoleManager.CreateAsync(MANAGERRoleToAdd);
            if (!MANAGERRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create MANAGER role!");
            }

            var SUPPLIERRoleToAdd = new clsRole()
            {
                Name = "SUPPLIER",
                Description = "تامین کننده",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "SUPPLIER",
                        Description = "SUPPLIER",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var SUPPLIERRoleResult = await _applicationRoleManager.CreateAsync(SUPPLIERRoleToAdd);
            if (!SUPPLIERRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create SUPPLIER role!");
            }


            var SUPERVISORRoleToAdd = new clsRole()
            {
                Name = "SUPERVISOR",
                Description = "سوپر وایزر",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "SUPERVISOR",
                        Description = "SUPERVISOR",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var SUPERVISORRoleResult = await _applicationRoleManager.CreateAsync(SUPERVISORRoleToAdd);
            if (!SUPERVISORRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create SUPERVISOR role!");
            }

            var DRIVERRoleToAdd = new clsRole()
            {
                Name = "DRIVER",
                Description = "راننده",
                RoleTranslates = new List<clsRoleTranslate>()
                {
                    new clsRoleTranslate()
                    {
                        Name = "DRIVER",
                        Description = "DRIVER",
                        LanguageId = _englishLanguageId
                    }
                }
            };
            var DRIVERRoleResult = await _applicationRoleManager.CreateAsync(DRIVERRoleToAdd);
            if (!DRIVERRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Cannot create DRIVER role!");
            }
            await _context.SaveChangesAsync();
        }
    }

    public async Task SeedFinancialYears()
    {
        if (!await _context.FinancialYears.AnyAsync())
        {
            // یک فروردین 1402
            var startDate = new DateTime(2023, 3, 21);

            // بیست و نه اسفند 1402
            var endDate = new DateTime(2024, 3, 19);
            _context.FinancialYears.Add(new clsFinancialYear()
            {
                FromDate = startDate,
                ToDate = endDate.AddDays(1).AddTicks(-1),
                Title = "سال مالی 1402",
                InsertDateTime = _now,
                IsOpen = true
            });
            await _context.SaveChangesAsync();
        }
    }
}