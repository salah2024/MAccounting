using Accounting.Application.Interface.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;
using System.Globalization;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;

public class GetAllRegisterCustomerWithVisitorIdAndCityIdService: IGetAllRegisterCustomerWithVisitorIdAndCityIdService
{
    private readonly IDataBaseContext _context;
    private PersianCalendar persianCalendar = new PersianCalendar();

    public GetAllRegisterCustomerWithVisitorIdAndCityIdService(IDataBaseContext context)
    {
        _context = context;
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
    public static string? ConvertGregorianToPersian(DateTime? gregorianDate)
    {
            if (gregorianDate == null)
            {
                return null;
            }

            PersianCalendar persianCalendar = new PersianCalendar();

            int year = persianCalendar.GetYear(gregorianDate.Value);
            int month = persianCalendar.GetMonth(gregorianDate.Value);
            int day = persianCalendar.GetDayOfMonth(gregorianDate.Value);

            
            return $"{year:D4}/{month:D2}/{day:D2}";
        }
    public static string? ConvertToPersianDate(DateTime? dateTime)
    {
            if (dateTime == null)
            {
                return null; // یا هر مقداری که می‌خواهید به جای تاریخ نال برگردانید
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
    public static string RemoveLeadingZeros(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        return input.TrimStart('0');
    }
    public ResultDto<List<ResultGetAllRegisterCustomerWithVisitorIdAndCityIdDto>> GetAllRegisterCustomerWithVisitorIdAndCityId(RequestGetAllRegisterCustomerWithVisitorIdAndCityIdDto request)
    {
            ResultDto<List<ResultGetAllRegisterCustomerWithVisitorIdAndCityIdDto>> resultDto =
                    new ResultDto<List<ResultGetAllRegisterCustomerWithVisitorIdAndCityIdDto>>();
            try
            {
                int rowsCount = 0;
                var query = _context.Users
                    .Include(c=>c.UserMoreInfoCustomerForApp)
                    .Include(upi => upi.CustomerPlaceInfos)
                    .ThenInclude(cpic => cpic.CustomerPlaceInfoClasses)
                    .Include(cpi => cpi.CustomerPlaceInfos)
                    .ThenInclude(cpi => cpi.CustomerPlaceInfoOtherCallNumberses)
                    .Include(cpi=> cpi.CustomerPlaceInfos)
                    .ThenInclude(cpi => cpi.CustomerPlaceInfoGuilds)
                    .Include(cpi => cpi.CustomerPlaceInfos)
                    .ThenInclude(cpm => cpm.CustomerPlaceMedias)
                    .ThenInclude(m => m.Media)
                    .ThenInclude(mt => mt.MediaType)
                    .ThenInclude(bit=>bit.BaseInfoType)
                    .ThenInclude(bi=>bi.BaseInfos)
                    .Include(cpi => cpi.CustomerPlaceInfos)
                    .ThenInclude(r => r.Route)
                    .ThenInclude(a => a.Area)
                    .ThenInclude(pc =>pc.ProvinceCity)
                    .Include(sm=>sm.UserInfoSocialNumbers)
                    .Where(u => u.CreatorId == request.VisitorId);
               
                if (request.sortBy == "byCreationSequenceDesc" || string.IsNullOrWhiteSpace(request.sortBy))
                {
                    query = query.OrderByDescending(c => c.UserMoreInfoCustomerForApp.CreationSequence);
                }
                if (request.sortBy == "byUpdateSequenceDesc")
                {
                    query = query.OrderByDescending(c => c.UserMoreInfoCustomerForApp.UpdateSequence);
                }
                if (request.sortBy == "byLastNameAsc")
                {
                    query = query.OrderBy(c => c.LastName);
                }
                if (request.sortBy == "byMaxOrderSizeAsc")
                {
                    query = query.OrderBy(c => c.UserMoreInfoCustomerForApp.CustomerMaxOrderSize);
                }
                if (request.sortBy == "byMaxOrderSizeDesc")
                {
                    query = query.OrderByDescending(c => c.UserMoreInfoCustomerForApp.CustomerMaxOrderSize);
                }
                if (request.CityId.HasValue)
                {
                    query = query.Where(u => u.CustomerPlaceInfos.Any(ci => ci.Route.Area.ProvinceCity.ID == request.CityId));
                }
                if (request.FromDate.HasValue)
                {
                    query = query.Where(fd => fd.InsertDateTime >= request.FromDate.Value);
                }
                if (request.filterBy?.gender != null)
                {
                    query = query.Where(fd => fd.Gender == request.filterBy.gender);
                }
                if (request.filterBy?.placeInfoCount.HasValue  == true)
                {
                    query = query.Where(fd => fd.UserMoreInfoCustomerForApp.CustomerPlaceCount == request.filterBy.placeInfoCount);
                }
                if (request.filterBy?.maxPersonnelCountInAllStoresCustomer.HasValue == true)
                {
                    query = query.Where(fd => fd.UserMoreInfoCustomerForApp.CustomerPlaceMaxPersonnelCountInAnyPlaceInfo == request.filterBy.maxPersonnelCountInAllStoresCustomer);
                }
                if (request.filterBy?.isAnyVideo.HasValue == true)
                {
                    query = query.Where(fd => fd.UserMoreInfoCustomerForApp.CustomerPlaceHasAnyVideoInAnyPlaceInfo == request.filterBy.isAnyVideo);
                }
                if (request.filterBy?.isAnyPhoto.HasValue == true)
                {
                    query = query.Where(fd => fd.UserMoreInfoCustomerForApp.CustomerPlaceHasAnyPhotoInAnyPlaceInfo == request.filterBy.isAnyPhoto);
                }
                if (request.filterBy?.isConfirmed.HasValue == true)
                {
                    query = query.Where(fd => fd.IsConfirm == request.filterBy.isConfirmed);
                }
                if ( request.filterBy?.keywords is { Count: > 0 })
                {
                    query = query.Where(fd => request.filterBy.keywords.All(kw =>
                        fd.UserMoreInfoCustomerForApp.KeyWords.Contains(kw)));
                }
                if (request.filterBy?.lstAllStoresRouteCustomer is { Count: > 0 })
                {
                    query = query.Where(fd => request.filterBy.lstAllStoresRouteCustomer.All(routeCustomer =>
                         fd.UserMoreInfoCustomerForApp.CityRoute.Contains(routeCustomer)));
                }
                if (request.filterBy?.lstClassAllStoresCustomer is { Count: > 0 })
                {
                    query = query.Where(fd => request.filterBy.lstClassAllStoresCustomer.Any(cs =>
                         fd.UserMoreInfoCustomerForApp.CustomerPlaceClass.Contains(cs)));
                }
                if (request.filterBy?.lstAllGuildsTypeIds is { Count: > 0 })
                {
                    query = query.Where(fd => request.filterBy.lstAllGuildsTypeIds.Any(g=>
                    fd.UserMoreInfoCustomerForApp.CustomerPlaceGuild.Contains(g)));
                }
                if (request.filterBy?.lstAllSocialMediaTypeIds is { Count: > 0 })
                {
                   query = query.Where(fd => request.filterBy.lstAllSocialMediaTypeIds.Any(sm =>
                    fd.UserMoreInfoCustomerForApp.CustomerSocialMedia.Contains(sm)));
                }
                if (request.ToDate.HasValue)
                {
                    query = query.Where(td => td.InsertDateTime <= request.ToDate.Value);
                } 
                resultDto.Data = query.Select(q=> new ResultGetAllRegisterCustomerWithVisitorIdAndCityIdDto()
                    {
                        CustomerId = q.Id,
                        FirstName = q.FirstName,
                        LastName = q.LastName,
                        Gender = q.Gender,
                        NationalCode = q.NationalCode,
                        InsertDate = ConvertToPersianDate(q.InsertDateTime),
                        UpdateTime = ConvertToPersianDate(q.UpdateDateTime),
                        Mobile = RemoveLeadingZeros(q.PhoneNumber),
                        BirthDate = ConvertToPersianDate(q.BirthDate),
                        CreatorId = q.CreatorId,
                        LanguageId = q.LanguageId,
                        NationalityId = q.NationalityId,
                        Email = q.Email,
                        CreationSequence = q.UserMoreInfoCustomerForApp.CreationSequence,
                        UpdateSequence = q.UserMoreInfoCustomerForApp.UpdateSequence,
                        IsConfirmed = q.IsConfirm,
                        ConfirmedTime = ConvertGregorianToPersian(q.ConfirmTime),
                        IsDeleted = q.IsDeleted,
                        HasTelegram = q.UserMoreInfoCustomerForApp.HasTelegram,
                        HasWhatsApp = q.UserMoreInfoCustomerForApp.HasWhatsApp,
                        CustomerMaxOrderSize = q.UserMoreInfoCustomerForApp.CustomerMaxOrderSize,
                        PlaceInfoCount = q.UserMoreInfoCustomerForApp.CustomerPlaceCount,
                        lstClassAllStoresCustomer = ConvertStringToGuidList(q.UserMoreInfoCustomerForApp.CustomerPlaceClass),
                        MaxPersonnelCountInAllStoresCustomer = q.UserMoreInfoCustomerForApp.CustomerPlaceMaxPersonnelCountInAnyPlaceInfo,
                        lstAllGuildsTypeIds = ConvertStringToGuidList(q.UserMoreInfoCustomerForApp.CustomerPlaceGuild),
                        lstAllSocialMediaTypeIds = ConvertStringToGuidList(q.UserMoreInfoCustomerForApp.CustomerSocialMedia),
                        lstAllStoresRouteCustomer = ConvertStringToGuidList(q.UserMoreInfoCustomerForApp.CityRoute),
                        IsAnyPhoto = q.UserMoreInfoCustomerForApp.CustomerPlaceHasAnyPhotoInAnyPlaceInfo,
                    IsAnyVideo = q.UserMoreInfoCustomerForApp.CustomerPlaceHasAnyVideoInAnyPlaceInfo,
                    Keywords = ConvertStringToGuidList(q.UserMoreInfoCustomerForApp.KeyWords)
                    //Keywords = new[] {  q.FirstName, q.LastName, q.PhoneNumber }
                    }).ToPaged(request.Page, request.PageSize, out rowsCount)
                    .ToList();
                resultDto.IsSuccess = true;
                resultDto.ListCount = resultDto.Data.Count;
                resultDto.Message = "The list was returned correctly";
                resultDto.ListCount = rowsCount;
            }
            catch(Exception)
            {
                resultDto.Message = ConstantKeys.InsertErrorMessageOccurred;
            }
            return resultDto;

        }
}