using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomerWithCustomerId;

namespace Accounting.Application.Services.Application.Customer.Queries.GetAllCustomerWithCustomerId;

public class GetAllCustomerWithCustomerIdService : IGetAllCustomerWithCustomerIdService
{
    private readonly IDataBaseContext _context;

    public GetAllCustomerWithCustomerIdService(IDataBaseContext context)
    {
            _context = context;
        }
    public static string? ConvertToPersianDate(DateTime? dateTime)
    {
            if (dateTime == null)
            {
                return null;
            }

            PersianCalendar persianCalendar = new PersianCalendar();
            int persianYear = persianCalendar.GetYear(dateTime.Value);
            int persianMonth = persianCalendar.GetMonth(dateTime.Value);
            int persianDay = persianCalendar.GetDayOfMonth(dateTime.Value);
            int hour = dateTime.Value.Hour;
            int minute = dateTime.Value.Minute;
            int second = dateTime.Value.Second;

            return $"{persianYear}/{persianMonth:00}/{persianDay:00}@{hour:00}:{minute:00}:{second:00}";
        }
    public static List<string> ConvertStringToGuidList(string input)
    {
            if (string.IsNullOrWhiteSpace(input))
            {
                return new List<string>(); // بازگرداندن یک لیست خالی اگر ورودی null یا خالی باشد
            }

            // تبدیل رشته به یک آرایه و سپس به یک لیست
            string[] guidsArray = input.Split(',');
            return new List<string>(guidsArray);
        }
    public static DateTime ConvertPersianToGregorian(string persianDate)
    {

            PersianCalendar persianCalendar = new PersianCalendar();
            string[] dateParts = persianDate.Split('/');
            int year = int.Parse(dateParts[0]);
            int month = int.Parse(dateParts[1]);
            int day = int.Parse(dateParts[2]);
            DateTime gregorianDate = persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
            return gregorianDate;
        }
    public static string? ConvertGregorianToPersian(DateTime? gregorianDate)
    {
            if (gregorianDate == null)
            {
                return null;
            }

            // ایجاد یک شیء از کلاس PersianCalendar
            PersianCalendar persianCalendar = new PersianCalendar();

            // استخراج سال، ماه و روز شمسی
            int year = persianCalendar.GetYear(gregorianDate.Value);
            int month = persianCalendar.GetMonth(gregorianDate.Value);
            int day = persianCalendar.GetDayOfMonth(gregorianDate.Value);

            // بازگشت تاریخ به صورت رشته در فرمت "yyyy/MM/dd"
            return $"{year:D4}/{month:D2}/{day:D2}";
        }
    public ResultIdsDto<List<ResultGetAllCustomerWithCustomerIdDto>> GetAllCustomerWithCustomerId(List<RequestGetAllCustomerWithCustomerIdDto> request)
    {
            var result = new ResultIdsDto<List<ResultGetAllCustomerWithCustomerIdDto>>();
            try
            {
                var customerIds = request.Select(r => r.CustomerId).ToList();
                var users = _context.Users
                    .Where(u => customerIds.Contains(u.Id))
                    .Include(x => x.UserMoreInfoCustomerForApp)
                    .Select(u => new ResultGetAllCustomerWithCustomerIdDto
                    {
                        CustomerId = u.Id,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Email = u.Email,
                        LanguageId = u.LanguageId,
                        NationalityId = u.NationalityId,
                        Mobile = u.PhoneNumber,
                        Gender = u.Gender,
                        NationalCode = u.NationalCode,
                        lstAllStoresRouteCustomer = ConvertStringToGuidList(u.UserMoreInfoCustomerForApp.CityRoute),
                        BirthDate = ConvertGregorianToPersian(u.BirthDate),
                        Keywords = ConvertStringToGuidList(u.UserMoreInfoCustomerForApp.KeyWords),
                        PlaceInfoCount = u.UserMoreInfoCustomerForApp.CustomerPlaceCount,
                        lstClassAllStoresCustomer = ConvertStringToGuidList(u.UserMoreInfoCustomerForApp.CustomerPlaceClass),
                        lstAllGuildsTypeIds = ConvertStringToGuidList(u.UserMoreInfoCustomerForApp.CustomerPlaceGuild),
                        MaxPersonnelCountInAllStoresCustomer = u.UserMoreInfoCustomerForApp.CustomerPlaceMaxPersonnelCountInAnyPlaceInfo,
                        IsAnyPhoto = u.UserMoreInfoCustomerForApp.CustomerPlaceHasAnyPhotoInAnyPlaceInfo,
                        IsAnyVideo = u.UserMoreInfoCustomerForApp.CustomerPlaceHasAnyVideoInAnyPlaceInfo,
                        lstAllSocialMediaTypeIds = ConvertStringToGuidList(u.UserMoreInfoCustomerForApp.CustomerSocialMedia),
                        CustomerMaxOrderSize = u.UserMoreInfoCustomerForApp.CustomerMaxOrderSize,
                        CreationSequence = u.UserMoreInfoCustomerForApp.CreationSequence,
                        UpdateSequence = u.UserMoreInfoCustomerForApp.UpdateSequence,
                        InsertDate = ConvertToPersianDate(u.InsertDateTime),
                        UpdateTime = ConvertToPersianDate(u.UpdateDateTime),
                        IsConfirmed = u.IsConfirm,
                        ConfirmedTime = ConvertGregorianToPersian(u.ConfirmTime),
                        HasTelegram = u.UserMoreInfoCustomerForApp.HasTelegram,
                        HasWhatsApp = u.UserMoreInfoCustomerForApp.HasWhatsApp,
                        CreatorId = u.CreatorId,

                    }).ToList();


                var foundCustomerIds = users.Select(u => u.CustomerId).ToList();
                var missingCustomerIds = customerIds.Except(foundCustomerIds).ToList();

                if (missingCustomerIds.Any())
                {
                    result.IsSuccess = false;
                    result.Message = $"Customer(s) with ID(s) {string.Join(", ", missingCustomerIds)} not found.";
                    result.Data = users;
                    result.IdsNotFoundInDataBase = missingCustomerIds;
                    result.CountIdsNotFound = missingCustomerIds.Count();
                }
                else
                {
                    result.IsSuccess = true;
                    result.Message = "Customers retrieved successfully";
                    result.Data = users;
                }


            }
            catch (Exception)
            {
                result.Message = "error catch";
            }

            return result;

        }



}
public class ResultIdsDto<T> : ResultDto<T>
{
    public List<Guid> IdsNotFoundInDataBase { get; set; }
    public int CountIdsNotFound { get; set; }

}