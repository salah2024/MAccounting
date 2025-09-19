using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Accounting.Common.Constants;
using Accounting.Common.Function;


namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;

public class GetAllLocationsPlaceOfCustomerService : IGetAllLocationsPlaceOfCustomerService
{
    private readonly IDataBaseContext _context;

    public GetAllLocationsPlaceOfCustomerService(IDataBaseContext context)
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
    public static string RemoveLeadingZeros(string input)
    {
        return input.TrimStart('0');
    }
    public async Task<ResultDto<List<ResultGetAllLocationsPlaceOfCustomerDto>>> GetAllLocationsPlaceOfCustomerAsync(RequestGetAllLocationsPlaceOfCustomerDto request)
    {
        var resultDto = new ResultDto<List<ResultGetAllLocationsPlaceOfCustomerDto>>();
        //try
        //{
        resultDto.Data = await _context.CustomerPlaceInfo
            .Where(c => c.UserInfoId == request.CustomerId)
            .Where(c=>c.Route.Area.ProvinceCity.ID == request.CityId)
            .OrderBy(o=>o.InsertDateTime)
            .Include(c => c.CustomerPlaceInfoMoreInfoForApp)
            .Include(c => c.CustomerPlaceInfoClasses)
            .ThenInclude(cpc => cpc.Class)
            .Include(r => r.Route)
            .ThenInclude(a => a.Area)
            .ThenInclude(p => p.ProvinceCity)
            .Include(ci => ci.CompanyInfo)
            .Include(ot => ot.OwnershipType)
            .Select(item => new ResultGetAllLocationsPlaceOfCustomerDto()
            {
                Lat = item.Lat,
                Lng = item.Lang,
                Address = item.Address,
                Name = item.Name,
                Phone = RemoveLeadingZeros(item.Phone),
                RouteId = item.RouteId,
                RouteTitle = item.Route.Name,
                PostalCode = item.PostalCode,
                ClassId = item.CustomerPlaceInfoClasses.Where(x => x.IsActive == true && x.IsDeleted == false).Select(c => (Guid?)c.ClassId).FirstOrDefault(),
                ClassTitle = item.CustomerPlaceInfoClasses.Select(c => c.Class.Name).FirstOrDefault() == null ? "" : item.CustomerPlaceInfoClasses.Select(c => c.Class.Name).FirstOrDefault(),
                CityId = item.CustomerPlaceInfoMoreInfoForApp.CityId,
                CityTitle = item.Route.Area.ProvinceCity.Name,
                AreaId = item.CustomerPlaceInfoMoreInfoForApp.AreaId,
                AreaTitle = item.Route.Area.Name,
                GuildId = item.CustomerPlaceInfoGuilds.Where(x=>!x.IsDeleted).Select(c => (Guid?)c.GuildId).FirstOrDefault(),
                GuildTitle = item.CustomerPlaceInfoGuilds.Select(c => c.Guild.Name).FirstOrDefault() == null ? "" : item.CustomerPlaceInfoGuilds.Select(c => c.Guild.Name).FirstOrDefault(),
                IsHasLicense = item.HasLicense,
                IsHoleSeller = item.WholeSaler,
                EconomicCode = item.CompanyInfo.EconomicCode,
                NationalCode = item.CompanyInfo.NationalCode,
                RegisterCode = item.CompanyInfo.RegisterCode,
                Metrazh = item.Metrazh,
                IsOwnerShipId = item.OwnershipType.ID,
                OwnerShipTitle = item.OwnershipType.Name,
                CreatorId = item.CreatorId,
                CustomerId = item.UserInfoId,
                CustomerPlaceInfoId = item.ID,
                IsLegalCustomer = item.CustomerPlaceInfoMoreInfoForApp.IsLegalCustomer,
                personnelCount = item.CustomerPlaceInfoMoreInfoForApp.PersonnelCount,
                Keywords = FunctionPublic.StringToArray(item.CustomerPlaceInfoMoreInfoForApp.Keywords),
                lstAllSocialMediaTypeIds = FunctionPublic.StringToArray(item.CustomerPlaceInfoMoreInfoForApp.LstAllSocialMediaTypeIds),
                IsAnyPhoto = item.CustomerPlaceInfoMoreInfoForApp.IsAnyPhoto,
                IsAnyVideo = item.CustomerPlaceInfoMoreInfoForApp.IsAnyVideo,
                MaxOrderSize = item.CustomerPlaceInfoMoreInfoForApp.MaxOrderSize,
                ConfirmedTime = ConvertToPersianDate(item.ConfirmTime),
                InsertDate = ConvertToPersianDate(item.InsertDateTime),
                IsConfirmed = item.Confirm,
                UpdateTime = ConvertToPersianDate(item.UpdateDateTime),
                IsDeleted = item.IsDeleted
            }).ToListAsync();
        resultDto.IsSuccess = true;
        resultDto.Message = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        //}
        //catch (Exception e)
        //{
        //    resultDto.Message = ConstantKeys.ListErrorMessageOccurred; //"An error occurred while listing";
        //}

        return resultDto;
    }
}