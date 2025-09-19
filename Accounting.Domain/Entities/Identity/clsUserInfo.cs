using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.CreditLimitForCustomer;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Accounting.Domain.Entities.Store.Product;
using Accounting.Domain.Entities.Store.ProductModel;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Domain.Entities.VerificationCodeManagment;
using Accounting.Domain.Entities.WorkFollow;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.UserManager;
using Microsoft.AspNetCore.Identity;
using Accounting.Domain.Entities.AuditableEntity;
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Accounting.Domain.Entities.Supplier;
using Accounting.Domain.Entities.Visitor;

namespace Accounting.Domain.Entities.Identity;

[Table("tblUserInfo")]
[Index(nameof(JpUserId), IsUnique = true)]
public class clsUserInfo : IdentityUser<Guid>, IAuditableEntity
{
    #region BaseEntityProperties

    public DateTime InsertDateTime { get; set; } = DateTime.Now;
    public bool IsDeleted { get; set; } = false;
    public DateTime? UpdateDateTime { get; set; }
    public DateTime? RemoveDateTime { get; set; }
    public Guid? CreatorId { get; set; }
    public Guid? UpdaterId { get; set; }
    public Guid? DeleterId { get; set; }

    [MaxLength(100)]
    public string? CustomPhoneNumber { get; set; }

    public int? JpUserId { get; set; }

    [MaxLength(1000)]
    public string? JpFirstName { get; set; }

    [MaxLength(1000)]
    public string? JpLastName { get; set; }

    [MaxLength(1000)]
    public string? JpPhoneNumber { get; set; }

    public bool FromJp { get; set; }

    [MaxLength(11)]
    public string? FinalPhoneNumber { get; set; }

    #endregion

    /// <summary>
    /// نام
    /// </summary>
    public string? FirstName { get; set; }
    /// <summary>
    /// نام خانوادگی
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// هش رمز عبور با Argon2
    /// </summary>
    [MaxLength(1000)]
    public string? HashedPasswordByArgon2 { get; set; }

    /// <summary>
    /// محل تولد
    /// </summary>
    public string? BirthPlace { get; set; }
    /// <summary>
    /// محل صدور شناسنامه
    /// </summary>
    public string? IssusePlace { get; set; }
    /// <summary>
    /// بخض صدور شناسنامه
    /// </summary>
    public string? AreaIssusePlace { get; set; }
    /// <summary>
    /// شماره شناسنامه
    /// </summary>
    public string? IdentityNumber { get; set; }
    /// <summary>
    /// تاریخ صدور شناسنامه
    /// </summary>
    public string? BirthCertificateDate { get; set; }
    /// <summary>
    /// شماره اظطراری
    /// </summary>
    public string? EmergencyNumber { get; set; } //شماره اظطراری  
    /// <summary>
    /// نام نمایشی
    /// </summary>
    public string? DisplayName { get; set; } = "";
    /// <summary>
    /// تاریخ تولد
    /// </summary>
    public DateTime? BirthDate { get; set; }
    /// <summary>
    /// کد ملی
    /// </summary>
    public string? NationalCode { get; set; }
    public string? Code { get; set; }

    [MaxLength(1000)]
    public string? DeviceId { get; set; }

    [MaxLength(1000)]
    public string? DeviceName { get; set; }

    /// <summary>
    /// جنسیت
    /// </summary>
    public bool Gender { get; set; } = true;
    /// <summary>
    /// ارسال عکس پرسنلی
    /// </summary>
    public bool IsLoadedImage { get; set; } = false;
    /// <summary>
    /// وضعیت کاربر
    /// </summary>
    public bool IsActive { get; set; } = true;
    /// <summary>
    /// ورود به اپلیکیشن
    /// </summary>
    public bool IsLoginApp { get; set; } = true;
    /// <summary>
    /// کد تایید
    /// </summary>
    public bool IsVerificationCode { get; set; } = false;
    /// <summary>
    /// زبان پیش فرض کاربر
    /// </summary>
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }

    /// <summary>
    /// ملیت کاربر
    /// </summary>
    [ForeignKey("Nationality")]
    public Guid NationalityId { get; set; }
    public clsProvinceCity Nationality { get; set; }
    public string? Address { get; set; }
    /// <summary>
    /// 1-Normal
    /// 2-From Store
    /// </summary>
    public int Type { get; set; } = 1;
    public bool IsConfirm { get; set; } = false;
    public DateTime? ConfirmTime { get; set; }
    /// <summary>
    /// کدی جهت بررسی اینکه کاربر بعد از کلیک برروی لینک ارسالی در ایمیل دریافتی 
    /// همان کد تولیدی از طرف ما باشد
    /// جهت تایید ایمیل وارد شده
    /// </summary>
    public Guid? EmailCheckCode { get; set; }

    /// <summary>
    /// ایمیل ثبت شده
    /// </summary>
    public bool HasEmail { get; set; }

    /// <summary>
    /// وضعیت تراز مشتری
    /// </summary>
    public BalanceStatus Status { get; set; }

    /// <summary>
    /// کل بستانکاری کاربر
    /// </summary>
    [Precision(28, 4)]
    public decimal TotalCredit { get; set; }

    /// <summary>
    /// کل بدهی کاربر
    /// </summary>
    [Precision(28, 4)]
    public decimal TotalDebt { get; set; }

    public virtual clsUserIdentity UserIdentity { get; set; }
    public clsVisitor? Visitor { get; set; }
    public virtual clsUserMoreInfoCustomerForApp UserMoreInfoCustomerForApp { get; set; }
    public virtual ICollection<clsVerificationCode> VerificationCode { get; set; }

    public virtual ICollection<clsUserInRole> UserInRoles { get; set; }
        = new List<clsUserInRole>();
    public virtual ICollection<UserLogin> UserLogins { get; set; }
    public virtual ICollection<clsCreditLimitForCustomer> CreditLimitForCustomers { get; set; }
    
    public virtual ICollection<clsCustomerPlaceInfo> CustomerPlaceInfos { get; set; }
    public virtual ICollection<clsUserInfoGuilds> UserInfoGuildses { get; set; }
    public virtual ICollection<clsUserPercentOff> UserPercentOffs { get; set; }
    public virtual ICollection<clsDocumentDetails> DocumentDetailses { get; set; }
    public virtual ICollection<clsUserInfoUserGroup> UserInfoUserGroups { get; set; }
    public virtual ICollection<clsStoreHouseReceipt> StoreHouseReceipts { get; set; }
    public virtual ICollection<clsWorkFollowLevel> WorkFollowLevels { get; set; }
    //public virtual ICollection<clsWorkFollowEventState> WorkFollowEventStates { get; set; }
    public virtual ICollection<clsUserInfoMedia> UserInfoMedias { get; set; }
    public virtual ICollection<clsUserMoreInfo> UserMoreInfos { get; set; }
    public virtual ICollection<clsVisitorExtraFactor> VisitorExtraFactors { get; set; }
    public virtual ICollection<clsSellFactor> SellFactors { get; set; }
    public virtual ICollection<clsSellFactorRequesterReceiver> SellFactorRequesterReceivers { get; set; }
    public virtual ICollection<clsSellFactorRequesterReceiver> SellFactorRequesterReceivers1 { get; set; }
    public virtual ICollection<clsSellFactor> SellFactorVisitors { get; set; }
    public virtual ICollection<clsUserBascketFavoriteStore> UserBascketFavoriteStores { get; set; }
    public virtual ICollection<clsProductReview> ProductReviews { get; set; }
    public virtual ICollection<clsProductRate> ProductRates { get; set; }
    public virtual ICollection<clsProductModelReview> ProductModelReviews { get; set; }
    public virtual ICollection<clsProductModelRate> ProductModelRates { get; set; }
    public virtual ICollection<clsUserInfoSocialNumber> UserInfoSocialNumbers { get; set; }
    public virtual ICollection<clsUserInfoOtherCallNumbers> UserInfoOtherCallNumberses { get; set; }
    public virtual ICollection<clsSellFactorPayingTypeMixedChequePaper> SellFactorPayingTypeMixedChequePapers { get; set; }
    public virtual ICollection<clsDocumentDetailsChequePaperReceived> DocumentDetailsChequePaperReceiveds { get; set; }
    public ICollection<clsUserAddress> UserAddress { get; set; }
    public ICollection<clsUserTokenJWT> UserTokenJWTs { get; set; }
    public ICollection<UserToken> UserTokens { get; set; }
    public ICollection<UserClaim> UserClaims { get; set; }
    public ICollection<clsUserToken> MyUserTokens { get; set; }
    public ICollection<clsUserInfoBankRank> UserInfoBankRanks { get; set; }
    public ICollection<clsOutgoingRemittance> OutgoingRemittanceDrivers { get; set; }
    public ICollection<clsSupplierInfos> SupplierInfos { get; set; }
    public ICollection<clsSendDebtSmsLog> SendDebtSmsLogs { get; set; } = new List<clsSendDebtSmsLog>();
}

public enum BalanceStatus : byte
{
    /// <summary>
    /// بستانکار
    /// </summary>
    Creditor,

    /// <summary>
    /// بدهکار
    /// </summary>
    Debtor,

    /// <summary>
    /// بالانس - تعادل
    /// </summary>
    Balanced
}