using Accounting.Common.Securities;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.UserManager;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Persistence.Context;

public class clsSeedData
{
    public void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<clsTask>().HasData(new clsTask
        {
            ParentId = new Guid(),
            Name = "AllTask",
            Description = "همه وظایف"
        });

        Guid gBaseInfoTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeId,
                Name = "Nature",
                Description = "ماهیت"
            });
        Guid gBaseInfoTypeIdDocType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdDocType,
                Name = "DocumentType",
                Description = "نوع سند"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdDocType,
                Name = "Normal",
                Description = "عادی",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdDocType,
                Name = "Referred",
                Description = "حواله",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdDocType,
                Name = "Opening",
                Description = "افتتاحیه",
                Order = 3
            });

        Guid gBaseInfoTypeIdBrand = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdBrand,
                Name = "Brand",
                Description = "برند"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdBrand,
                Name = "برند ۱",
                Description = "برند ۱",
                Order = 1
            });

        Guid gBaseInfoTypeIdChequeType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdChequeType,
                Name = "ChequeType",
                Description = "نوع چک"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdChequeType,
                Name = "صیادی",
                Description = "صیادی",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdChequeType,
                Name = "قدیم",
                Description = "قدیم",
                Order = 2
            });

        Guid gBaseInfoTypeIdMenuUseType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdMenuUseType,
                Name = "MenuUseType",
                Description = "نوع استفاده منو"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdMenuUseType,
                Name = "Category",
                Description = "دسته بندی",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdMenuUseType,
                Name = "Product",
                Description = "محصول",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdMenuUseType,
                Name = "PageForAdv",
                Description = "صفحه برای تبلیغ",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdMenuUseType,
                Name = "Nothing",
                Description = "هیچ",
                Order = 4
            });

        Guid gBaseInfoTypeIdChequePaperStatus = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdChequePaperStatus,
                Name = "ChequePaperStatus",
                Description = "وضعیت چک"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdChequePaperStatus,
                Name = "NotIssued",
                Description = "صادر نشده",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdChequePaperStatus,
                Name = "Issued",
                Description = "صادر شده",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdChequePaperStatus,
                Name = "Passed",
                Description = "پاس شده",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdChequePaperStatus,
                Name = "Returned",
                Description = "برگشتی",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdChequePaperStatus,
                Name = "Cancellation",
                Description = "ابطالی",
                Order = 5
            });

        Guid gBaseInfoTypeIdStoreTabsContentType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdStoreTabsContentType,
                Name = "StoreTabsContentType",
                Description = "نوع محتوای تب های فروشگاه"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "Tab1",
                Description = "محصولات منتخب",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "Tab2",
                Description = "تخفیف خورده",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "Tab3",
                Description = "پر بازدید",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "BestSelling_Tab1",
                Description = "پرفروش ترین محصولات - تب 1",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "BestSelling_Tab2",
                Description = "پرفروش ترین محصولات - تب 2",
                Order = 5
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "BestSelling_Tab3",
                Description = "پرفروش ترین محصولات - تب 3",
                Order = 6
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "BestSelling_Tab4",
                Description = "پرفروش ترین محصولات - تب 4",
                Order = 7
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "Off_Right",
                Description = "محصولات دارای تخفیف ویژه به مدت محدود - راست",
                Order = 8
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdStoreTabsContentType,
                Name = "Off_Left",
                Description = "محصولات دارای تخفیف ویژه به مدت محدود - چپ",
                Order = 9
            });


        Guid gBaseInfoTypeIdMediaType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdMediaType,
                Name = "MediaType",
                Description = "نوع رسانه"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdMediaType,
                Name = "Photo",
                Description = "عکس",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdMediaType,
                Name = "Video",
                Description = "ویدیو",
                Order = 2
            });

        Guid gDebtorId = Guid.NewGuid();
        Guid gCreditorId = Guid.NewGuid();
        Guid gNeutralId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                ID = gDebtorId,
                BaseInfoTypeId = gBaseInfoTypeId,
                Name = "Debtor",
                Description = "بدهکار",
                Order = 1
            },
            new clsBaseInfo
            {
                ID = gCreditorId,
                BaseInfoTypeId = gBaseInfoTypeId,
                Name = "Creditor",
                Description = "بستانکار",
                Order = 2
            },
            new clsBaseInfo
            {
                ID = gNeutralId,
                BaseInfoTypeId = gBaseInfoTypeId,
                Name = "Neutral",
                Description = "خنثی",
                Order = 3
            });

        modelBuilder.Entity<clsAccountingHead>().HasData(
            new clsAccountingHead
            {
                Name = "asset",
                Code = "01",
                Color = "#ffffff",
                IsAlways = true,
                Description = "دارایی",
                Nature = gDebtorId,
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
                Nature = gCreditorId,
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
                Nature = gCreditorId,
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
                Nature = gDebtorId,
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
                Name = "Income",
                Code = "05",
                Color = "#ffffff",
                IsAlways = false,
                Description = "درآمد",
                Nature = gCreditorId,
                QuickCode = "0",
                IsActive = true,
                IsCommercial = false,
                IsDeleted = false,
                IsHasActionToChild = false,
                IsHasChild = true,
                IsPerson = false,
                UseBuyAndSell = true,
                ParentId = null
            });

        Guid gBaseInfoTypeFunctionsTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeFunctionsTypeId,
                Name = "NatureTypeForFunctionsType",
                Description = "نوع ماهیت متدها،Insert,Update,Delete,..."
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeFunctionsTypeId,
                Name = "Select",
                Description = "انتخاب",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeFunctionsTypeId,
                Name = "Insert",
                Description = "درج",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeFunctionsTypeId,
                Name = "Update",
                Description = "ویرایش",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeFunctionsTypeId,
                Name = "Delete",
                Description = "حذف",
                Order = 4
            });


        Guid gBaseInfoTypeProductModelOffUseForId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeProductModelOffUseForId,
                Name = "ProductModelOffUseFor",
                Description = "تخفیف مدل محصول استفاده برای"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeProductModelOffUseForId,
                Name = "Store",
                Description = "فروشگاه",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeProductModelOffUseForId,
                Name = "InnerSystem",
                Description = "سیستم داخلی",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeProductModelOffUseForId,
                Name = "AllSystem",
                Description = "کل سیستم",
                Order = 3
            });

        Guid gBaseInfoAccountTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoAccountTypeId,
                Name = "AccountType",
                Description = "نوع حساب بانکی"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoAccountTypeId,
                Name = "Continued",
                Description = "جاری",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoAccountTypeId,
                Name = "loan",
                Description = "قرض الحسنه",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoAccountTypeId,
                Name = "long time",
                Description = "بلند مدت",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoAccountTypeId,
                Name = "short time",
                Description = "کوتاه مدت",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoAccountTypeId,
                Name = "saving",
                Description = "پس انداز",
                Order = 5
            });

        Guid gBaseInfoTypeIdPricingType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdPricingType,
                Name = "PricingType",
                Description = "روش قیمت گذاری"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdPricingType,
                Name = "Manual",
                Description = "دستی"
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdPricingType,
                Name = "FIFO",
                Description = "fifo",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdPricingType,
                Name = "LIFO",
                Description = "lifo",
                Order = 2
            });

        Guid gBaseInfoTypeIdOwnershipType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdOwnershipType,
                Name = "OwnershipType",
                Description = "نوع مالکیت"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdOwnershipType,
                Name = "Owner",
                Description = "ملکی",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdOwnershipType,
                Name = "Rental",
                Description = "استیجاری",
                Order = 2
            });

        Guid gBaseInfoTypeIdProductUnit = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdProductUnit,
                Name = "ProductUnit",
                Description = "واحدهای اندازه گیری"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdProductUnit,
                Name = "Package",
                Description = "بسته",
                Order = 5
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdProductUnit,
                Name = "number",
                Description = "عدد",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdProductUnit,
                Name = "gram",
                Description = "گرم",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdProductUnit,
                Name = "Meter",
                Description = "متر",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdProductUnit,
                Name = "Carton",
                Description = "کارتن",
                Order = 6
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdProductUnit,
                Name = "kilogram",
                Description = "کیلوگرم",
                Order = 4
            });

        Guid gBaseInfoAccountingTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoAccountingTypeId,
                Name = "AccountingType",
                Description = "نحوه حسابداری"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoAccountingTypeId,
                Name = "Periodic",
                Description = "ادواری",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoAccountingTypeId,
                Name = "Continual",
                Description = "دائمی",
                Order = 2
            });

        Guid gBaseInfoRangesSellPriceId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoRangesSellPriceId,
                Name = "RangesSellPrice",
                Description = "قیمت فروش محدوده ها"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoRangesSellPriceId,
                Name = "Country",
                Description = "کشور",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoRangesSellPriceId,
                Name = "Province",
                Description = "استان",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoRangesSellPriceId,
                Name = "City",
                Description = "شهر",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoRangesSellPriceId,
                Name = "Area",
                Description = "ناحیه",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoRangesSellPriceId,
                Name = "Route",
                Description = "مسیر",
                Order = 5
            });

        Guid gBaseInfoCarryPriceTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoCarryPriceTypeId,
                Name = "CarryPriceType",
                Description = "نحوه سند شدن هزینه حمل"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoCarryPriceTypeId,
                Name = "Divide between products",
                Description = "همراه با کالا سند شود",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoCarryPriceTypeId,
                Name = "be calculated separately",
                Description = "بصورت جدا سند گردد",
                Order = 1
            });

        Guid gBaseInfoGeneratePasswordForNewUserTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoGeneratePasswordForNewUserTypeId,
                Name = "GeneratePasswordForNewUserType",
                Description = "نحوه تولید رمز عبور کاربر ثبت نام شده"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoGeneratePasswordForNewUserTypeId,
                Name = "Definition",
                Description = "قابل تعریف",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoGeneratePasswordForNewUserTypeId,
                Name = "RandomAndSendSms",
                Description = "ایجاد بصورت Random و ارسال توسط SMS",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoGeneratePasswordForNewUserTypeId,
                Name = "MobileNum",
                Description = "شماره موبایل",
                Order = 3
            });

        Guid gBaseInfoStorehouseReceiptPayingTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoStorehouseReceiptPayingTypeId,
                Name = "StorehouseReceiptPayingType",
                Description = "نحوه تسویه رسید انبار (فاکتور خرید)"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoStorehouseReceiptPayingTypeId,
                Name = "Creditor",
                Description = "بستانکاری",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoStorehouseReceiptPayingTypeId,
                Name = "Cash",
                Description = "نقدی",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoStorehouseReceiptPayingTypeId,
                Name = "Cheque",
                Description = "چک",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoStorehouseReceiptPayingTypeId,
                Name = "Pos",
                Description = "کارت خوان",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoStorehouseReceiptPayingTypeId,
                Name = "CartToCart",
                Description = "کارت به کارت",
                Order = 5
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoStorehouseReceiptPayingTypeId,
                Name = "Mixed",
                Description = "ترکیبی",
                Order = 6
            });
        ////////////////////
        Guid gBaseInfoSocialNumberId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoSocialNumberId,
                Name = "SocialNumberType",
                Description = "نوع شماره فضای مجازی"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSocialNumberId,
                Name = "Telegram",
                Description = "تلگرام",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSocialNumberId,
                Name = "WhatsUp",
                Description = "واتساپ",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSocialNumberId,
                Name = "Viber",
                Description = "وایبر",
                Order = 3
            });
        ////////
        Guid gBaseInfoLanguageId = Guid.NewGuid();
        Guid gBaseInfoEnglishId = Guid.Parse("0062a43c-93e9-408e-9f11-c4b45143730c");
        Guid gBaseInfoFarsiId = Guid.Parse("6f72faf8-0f50-4c8b-980b-c35998e37fda");
        Guid gBaseInfoKurdiId = Guid.Parse("fc93d04d-d2cf-492a-be0d-4c85ef012f90");
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoLanguageId,
                Name = "Language",
                Description = "زبان"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                ID = gBaseInfoFarsiId,
                BaseInfoTypeId = gBaseInfoLanguageId,
                Name = "fa-IR",
                Description = "Farsi",
                Order = 1
            },
            new clsBaseInfo
            {
                ID = gBaseInfoEnglishId,
                BaseInfoTypeId = gBaseInfoLanguageId,
                Name = "en-US",
                Description = "English",
                Order = 2
            },
            new clsBaseInfo
            {
                ID = gBaseInfoKurdiId,
                BaseInfoTypeId = gBaseInfoLanguageId,
                Name = "ku-IR",
                Description = "Kurdi",
                Order = 3
            });

        Guid gBaseInfoSellFactorPayingTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoSellFactorPayingTypeId,
                Name = "SellFactorPayingType",
                Description = "نحوه تسویه فاکتور فروش"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSellFactorPayingTypeId,
                Name = "Debtor",
                Description = "بدهکاری",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSellFactorPayingTypeId,
                Name = "Cash",
                Description = "نقدی",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSellFactorPayingTypeId,
                Name = "Cheque",
                Description = "چک",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSellFactorPayingTypeId,
                Name = "Pos",
                Description = "کارت خوان",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSellFactorPayingTypeId,
                Name = "CartToCart",
                Description = "کارت به کارت",
                Order = 5
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSellFactorPayingTypeId,
                Name = "Online",
                Description = "پرداخت اینترنتی",
                Order = 6
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoSellFactorPayingTypeId,
                Name = "Mixed",
                Description = "ترکیبی",
                Order = 7
            });

        Guid gBaseInfoTypeToolsOnFormId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeToolsOnFormId,
                Name = "ToolsOnForm",
                Description = "ابزارهای رو فرم همانند Button,Table"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeToolsOnFormId,
                Name = "Button",
                Description = "دکمه",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeToolsOnFormId,
                Name = "Table",
                Description = "جدول",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeToolsOnFormId,
                Name = "ListBox",
                Description = "لیست باکس",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeToolsOnFormId,
                Name = "ComboBox",
                Description = "کومبو باکس",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeToolsOnFormId,
                Name = "CheckBox",
                Description = "چک باکس",
                Order = 5
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeToolsOnFormId,
                Name = "RadioButton",
                Description = "دکمه رادیویی",
                Order = 6
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeToolsOnFormId,
                Name = "TextBox",
                Description = "تکست باکس",
                Order = 7
            });

        modelBuilder.Entity<clsQuestionSetting>().HasData(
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
                Question = "Enter the toll",
                Description = "میزان عوارض را وارد نمایید",
                CorrespondingInBaseInfoType = null,
                ObjectShowTypeName = "number",
                Abbreviation = "EToll",
                Order = 5
            },
            new clsQuestionSetting
            {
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
                Question = "Choose the AccountingHead - StorehouseReciept - Debtor - Paid - Chequeing Type",
                Description = "انتخاب سرفصل حسابها - رسید انبار - طرف بدهکار - پرداخت شده - نحوه پرداخت چک",
                CorrespondingInBaseInfoType = null,
                ObjectShowTypeName = "SelectAccountingHead",
                Abbreviation = "CAHSRDPChequeT",
                Order = 12
            },
            new clsQuestionSetting
            {
                Question = "Choose the AccountingHead - StorehouseReciept - Creditor - Paid - Chequeing Type",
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
            new clsQuestionSetting
            {
                Question = "Choose the AccountingHead - StorehouseReciept - CarryPrice - Creditor",
                Description = "انتخاب سرفصل حسابها - رسید انبار - هزینه حمل - طرف بستانکار",
                CorrespondingInBaseInfoType = null,
                ObjectShowTypeName = "SelectAccountingHead",
                Abbreviation = "CAHSHCPC",
                Order = 18
            },
            new clsQuestionSetting
            {
                Question = "Choose the AccountingHead - StorehouseReciept - CarryPrice - Debtor",
                Description = "انتخاب سرفصل حسابها - رسید انبار - هزینه حمل - طرف بدهکار",
                CorrespondingInBaseInfoType = null,
                ObjectShowTypeName = "SelectAccountingHead",
                Abbreviation = "CAHSHCPD",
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
                Abbreviation = "CASFCPSendCT",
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
            });

        Guid gBaseInfoTypeIdCommissionOffTabletShow = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdCommissionOffTabletShow,
                Name = "CommissionOffTabletShow",
                Description = "commissionofftabletshow"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdCommissionOffTabletShow,
                Name = "Commission",
                Description = "کمسیون",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdCommissionOffTabletShow,
                Name = "Off",
                Description = "تخفیف",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdCommissionOffTabletShow,
                Name = "TabletShow",
                Description = "نمایش در تبلت",
                Order = 3
            });

        Guid gDefaultPasswordForNewUser = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gDefaultPasswordForNewUser,
                Name = "DefaultPasswordForNewUser",
                Description = "پیش فرض رمزعبور کاربر جدید"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gDefaultPasswordForNewUser,
                Name = "RandomAndSendSMS",
                Description = "تصادفی و ارسال توسط پیامک",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gDefaultPasswordForNewUser,
                Name = "Definition",
                Description = "تعریفی",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gDefaultPasswordForNewUser,
                Name = "MobileNum",
                Description = "شماره موبایل",
                Order = 3
            });

        Guid gBaseInfoTypeIdValueType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdValueType,
                Name = "ValueType",
                Description = "نوع مقادیر"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdValueType,
                Name = "%",
                Description = "درصد",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdValueType,
                Name = "Currency",
                Description = "ارز",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdValueType,
                Name = "Num",
                Description = "عدد",
                Order = 3
            });

        Guid gBaseInfoTypeIdCurrencyOrPercentType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdValueType,
                Name = "CurrencyOrPercentType",
                Description = "نوع ارز یا درصد"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdValueType,
                Name = "%",
                Description = "درصد",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdValueType,
                Name = "Currency",
                Description = "ارز",
                Order = 2
            });

        Guid gBaseInfoPostInPlaceType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoPostInPlaceType,
                Name = "PostInPlaceType",
                Description = "سمت در محل کار"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoPostInPlaceType,
                Name = "Seller",
                Description = "فروشنده",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoPostInPlaceType,
                Name = "WarehouseKeeper",
                Description = "انبار دار",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoPostInPlaceType,
                Name = "Accountant",
                Description = "حسابدار",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoPostInPlaceType,
                Name = "Partner",
                Description = "شریک",
                Order = 4
            });

        Guid gStoreHouseReceiptTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gStoreHouseReceiptTypeId,
                Name = "StoreHouseReceiptType",
                Description = "نوع رسید انبار (فاکتور خرید)"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gStoreHouseReceiptTypeId,
                Name = "Normal",
                Description = "معمولی",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gStoreHouseReceiptTypeId,
                Name = "The balance of the first period",
                Description = "موجودی اول دوره",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gStoreHouseReceiptTypeId,
                Name = "Trust from a colleague",
                Description = "امانی از همکار",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gStoreHouseReceiptTypeId,
                Name = "trust purchase",
                Description = "خرید امانی",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gStoreHouseReceiptTypeId,
                Name = "asset",
                Description = "اموال",
                Order = 5
            });

        Guid gSellFactorTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gSellFactorTypeId,
                Name = "SellFactorType",
                Description = "نوع فاکتور فروش"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gSellFactorTypeId,
                Name = "Normal",
                Description = "معمولی",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gSellFactorTypeId,
                Name = "Domestic consumption",
                Description = "مصرف داخلی",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gSellFactorTypeId,
                Name = "trust to colleague",
                Description = "امانی به همکار",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gSellFactorTypeId,
                Name = "trust to representative",
                Description = "امانی به نماینده",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gSellFactorTypeId,
                Name = "trust sale",
                Description = "فروش امانی",
                Order = 5
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gSellFactorTypeId,
                Name = "asset",
                Description = "اموال",
                Order = 6
            });

        Guid gBaseInfoWorkFollowTypeId = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoWorkFollowTypeId,
                Name = "WorkFollow",
                Description = "گردش کار"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoWorkFollowTypeId,
                Name = "BuyFactor-StorehouseReceipt",
                Description = "فاکتور خرید -حواله انبار",
                Order = 1
            });


        Guid gBaseInfoCurrencyType = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoCurrencyType,
                Name = "CurrencyType",
                Description = "نوع ارز"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoCurrencyType,
                Name = "Rial",
                Description = "ریال",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoCurrencyType,
                Name = "$",
                Description = "دلار",
                Order = 3
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoCurrencyType,
                Name = "Dinar",
                Description = "دینار",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoCurrencyType,
                Name = "Euro",
                Description = "یورو",
                Order = 4
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoCurrencyType,
                Name = "Pond",
                Description = "پوند",
                Order = 5
            });

        //Guid MngId = Guid.NewGuid();
        //modelBuilder.Entity<clsRole>().HasData(new clsRole
        //{
        //    Name = "Visitor",
        //    Description = "ویزیتور"
        //},
        //new clsRole
        //{
        //    Name = "Customer",
        //    Description = "مشتری"
        //},
        //new clsRole
        //{
        //    Id = MngId,
        //    Name = "SuperVisor",
        //    Description = "مدیر"
        //},
        //new clsRole
        //{
        //    Id = MngId,
        //    Name = "Supplier",
        //    Description = "تامین کننده"
        //});

        Guid IranId = Guid.NewGuid();
        Guid IraqId = Guid.NewGuid();
        modelBuilder.Entity<clsProvinceCity>().HasData(new clsProvinceCity
        {
            ID = IranId,
            Name = "Iran",
            Des = "ایران",
            ParentId = new Guid(),
            Priority = 1,
            IsDeleted = false,
        },
            new clsProvinceCity
            {
                ID = IraqId,
                Name = "Iraq",
                Des = "عراق",
                ParentId = new Guid(),
                Priority = 2,
                IsDeleted = false,
            });

        Guid UserId = Guid.NewGuid();
        modelBuilder.Entity<clsUserInfo>().HasData(new clsUserInfo
        {
            Id = UserId,
            FirstName = "ادمین",
            LastName = "",
            PhoneNumber = "",
            NationalCode = "",
            NationalityId = IranId,
            Gender = true,
            LanguageId = gBaseInfoEnglishId,
            Address = ""
        });
        modelBuilder.Entity<clsUserIdentity>().HasData(new clsUserIdentity
        {
            ID = 1,
            UserInfoId = UserId,
            UserName = "Admin",
            Password = HashEncode.HashPassword("1234")
        });

        //modelBuilder.Entity<clsUserInRole>().HasData(new clsUserInRole
        //{
        //    UserId = UserId,
        //    RoleId = MngId
        //});

        Guid gBaseInfoTypeIdSourceRequest = Guid.NewGuid();
        modelBuilder.Entity<clsBaseInfoType>().HasData(
            new clsBaseInfoType
            {
                ID = gBaseInfoTypeIdSourceRequest,
                Name = "SourceRequest",
                Description = "منبع درخواست"
            });
        modelBuilder.Entity<clsBaseInfo>().HasData(
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdSourceRequest,
                Name = "InnerWebSite",
                Description = "داخلی",
                Order = 1
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdSourceRequest,
                Name = "Tablet",
                Description = "تبلت",
                Order = 2
            },
            new clsBaseInfo
            {
                BaseInfoTypeId = gBaseInfoTypeIdSourceRequest,
                Name = "StoreWebSite",
                Description = "وبسایت فروشگاهی",
                Order = 3
            });

        //modelBuilder.Entity<clsLanguageKeyValue>().HasData(new clsLanguageKeyValue
        //{
        //    Name= "Models",
        //    Description="",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "Visitors",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "AccountingHead",
        //    Description = "سرفصل حساب ها",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "Delete",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "UserGroup",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "Cash",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "BarCode",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "Area",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "CostCenterItemsName",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "allCreditorAmount",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "$",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "UserRolesInSystem",
        //    Description = "",
        //},
        //new clsLanguageKeyValue
        //{
        //    Name = "LanguageKeyValueName",
        //    Description = "",
        //});
    }
}