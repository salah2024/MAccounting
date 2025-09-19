using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomerWithCustomerId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Function;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomerWithCustomerId;

public class GetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdService: IGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdService
{
    private readonly IDataBaseContext _context;

    public GetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdService(IDataBaseContext context)
    {
        _context = context;
    }
    
    public static string RemoveLeadingZeros(string input)
    {
        return input.TrimStart('0');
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

    public  ResultDto<List<ResultGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto>> GetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdAsync(List<RequestGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto> request)
    {
        var ids = request.Select(c => c.CustomerPlaceInfoId).ToList();
        try
        {
            var resultDto = new ResultDto<List<ResultGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto>>();
            List<ResultGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto>
                lstGetAllLocationsPlaceOfCustomerWithCustomerId =
                    new List<ResultGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto>();

            ResultGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto GetAllLocationsPlaceOfCustomerWithCustomerId =
                    new ResultGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto();
                lstGetAllLocationsPlaceOfCustomerWithCustomerId = _context.CustomerPlaceInfo
                    .Where(c => ids.Contains(c.ID))
                    .Include(c => c.CustomerPlaceInfoMoreInfoForApp)
                    .Include(c => c.CustomerPlaceInfoClasses)
                    .ThenInclude(cpc => cpc.Class)
                    .Include(r => r.Route)
                    .ThenInclude(a => a.Area)
                    .ThenInclude(p => p.ProvinceCity)
                    .Include(ci => ci.CompanyInfo)
                    .Include(ot => ot.OwnershipType)
                    .Select(item => new ResultGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto()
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
                        AreaId = item.Route.Area.ID,
                        AreaTitle = item.Route.Area.Name,
                        GuildId = item.CustomerPlaceInfoGuilds.Select(c => (Guid?)c.GuildId).FirstOrDefault(),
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
                        IsDeleted = item.IsDeleted,
                        
                    }).ToList();
                    

            
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.ListMessageCorrectly;
            resultDto.Data = lstGetAllLocationsPlaceOfCustomerWithCustomerId;
            return resultDto;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}