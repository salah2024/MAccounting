using Accounting.Domain.Entities.BaseInfo;

namespace Accounting.Common.Constants;

public static class ConstantKeys
{
    public static string JpIp = "78.39.235.128";
    //public static string JpIp = "31.25.133.149";
    public static string JpConnectionString =>
        $"Server={JpIp};Database=accounting;MultipleActiveResultSets=True;User id=JpUser;Password=1234;Encrypt=False";
    //public const string JpConnectionString = "Server=.;Database=accounting;MultipleActiveResultSets=True;Trusted_Connection=True;Encrypt=False";
    //public const string JpConnectionString = "Server=31.25.133.149;Database=accounting;User id=JpUser;Password=1234;MultipleActiveResultSets=True;Encrypt=False";
    public const string GeneralError = "Something wrong!";
    public const string InsertErrorMessageOccurred = "An error occurred while inserting";
    public const string UpdateErrorMessageOccurred = "An error occurred while updating";
    public const string ListMessageCorrectly = "The list was returned correctly";
    public const string ListErrorMessageOccurred = "An error occurred while listing";
    public const string InsertDoneSuccessfully = "insert was done correctly";
    public const string UpdateDoneSuccessfully = "Update was successful";
    public const string DeleteDoneSuccessfully = "Delete was successful";
    public const string RecordFound = "The record found";
    public const string InvalidCustomerId = "Invalid CustomerId";
    public const string MobileNotInsert = "the mobile was not inserted";
    public const string RecordNotFound = "The record was not found";
    public const string FileReturnSuccessfully = "the file was returned correctly";
    public const string DbBackUpFolderName = "DbBackups";
    public const string RecordHasAlreadyDeleted = "Record has been deleted already";
    public const string ConfirmIsSuccess = "Confirm is successful";
    public const string UnConfirmIsSuccess = "UnConfirm is successful";
    public const string UserNotFound = "User Not Found";
    public const string CustomerPlaceInfoNotFound = "Customer Place Info Not Found";
    public const string CountGreaterThanExist = "Count of request product greater than exist in Storehouse";
    public const string CountWithOpenFactorGreaterThanExist = "Count of request product with open factor greater than exist in Storehouse";
    public const string ActiveSuccess = "Record activation was successful";
    public const string DeActiveSuccess = "Record activation was not successful";
    public const string EventConfirm = "this event has been confirmed";
    public const string RecordConfirmed = "this record has confirmed,can not edit it";
    public const string RecordUnConfirmed = "this record unconfirmed";
    public const string CodeRepeated = "the entered code is repeated";
    public const string SellerNotFound = "the seller can not be found";
    public const string WorkflowOneActive = "each workflow Type can only have one active workflow";
    public const string WorkFollowWasUsed = "the WorkFollow was used,can not delete it";
    public const string CanNotChangeCode = "can not change code,the code was douplicate";
    public const string CanNotChangeCodeItemHasChild = "can not change code,the item has child";
    public const string UserNameOrPasswordIncorrect = "UserName Or Password incorrect";
    public const string DeviceIdIncorrect = "DeviceId incorrect";
    public const string DeviceIdOrDeviceNameIsEmpty = "DeviceId Or DeviceName Is Empty";
    public const string UserConfirmedSuccessfully = "user confirmed successfully";
    public const string AccessApplicationDisabled = "Access Application Disabled";
    public const string ApplicationDisabled = "Application Disabled";
    public const string UserDisabled = "User Disabled";
    public const string ListEmpty = "The list is empty";
    public const string ExistSomeError = "there is exist one or some errors";
    public const string EmailEmpty = "Email is empty";
    public const string EmailNotValid = "Enter Email Not Valid";
    public const string ErrorRemovePassword = "Error removing current password.";
    public const string SuccessAddPassword = "Password changed successfully";
    public const string PasswordDoNotMatch = "Passwords do not match";
    public const string PasswordIsSameAsOld = "Password Is Same As Old";
    public const string ProductPrizeDoesNotExist = "this product for the prize does not exist or the stock count is lower than the requested quantity";
    public static Guid VisitorRoleId;
    public static Guid DriverRoleId;
    public static Guid DistributorRoleId;
    public static Guid CustomerRoleId;
    public static Guid EnglishLanguageId;
    public static Guid PersianLanguageId;
    public static Guid IranId;
    public static Guid BaseInfoPercentId;
    public static Guid BaseInfoCurrentSystemCurrencyId;
    public static decimal? SystemToll = 4;
    public static decimal? SystemTax = 6;
    public static string SystemTollAndTaxTypeName = "%";
    public static List<Guid>? GuildIds;
    // آیا ارز جاری سیستم اعشار دارد یا خیر ؟
    // اگر ارز جاری سیستم یورو باشد این مورد ترو میشود
    public static bool CurrentSystemCurrencyHasDecimal;

    //ارز جاری سیستم
    public static Guid CurrentSystemCurrency;

    // اگر ارز جاری سیستم اعشار بود، تعداد ارقام اعشار چند عدد باشد ؟
    public static byte? CurrentSystemCurrencyDecimalCount;
    public static class MemoryCacheConstants
    {
        public const string AllRoutesInTree = nameof(AllRoutesInTree);
    }

    // نام تقویم پیشفرض سیستم
    public static string DefaultSystemCalendarName;
    // روز اول هفته تقویم سیستم
    public static string DefaultSystemStartDayOfWeek;
    public static clsFinancialYear? CurrentFinancialYear { get; set; }
}