using Accounting.Application.Interface.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;

public class GetCustomerPlaceWithCustomerPlaceIdService(IDataBaseContext context)
    : IGetCustomerPlaceWithCustomerPlaceIdService
{
    private IDataBaseContext _context = context;

    public async Task<ResultGetCustomerPlaceWithCustomerPlaceIdDto?> GetCustomerPlaceWithCustomerPlaceIdAsync(RequestGetCustomerPlaceWithCustomerPlaceIdDto request)
    {
        var result = await _context.CustomerPlaceInfo
            .Where(c => c.ID == request.CustomerPlaceInfoId)
            .Select(item => new
            {
                CustomerPlaceInfoId = item.ID,
                CustomerId = item.UserInfoId,
                Name = item.Name,
                NationalCode = item.CompanyInfo.NationalCode,
                EconomicCode = item.CompanyInfo.EconomicCode,
                RegisterCode = item.CompanyInfo.RegisterCode,
                RouteId = item.RouteId,
                AreaId = item.Route.AreaId,
                CityId = item.Route.Area.ProvinceCityId,
                ProvinceId = item.Route.Area.ProvinceCity.ParentId,
                CountryId = item.Route.Area.ProvinceCity.Parent.ParentId,
                Metrazh = item.Metrazh,
                ClassId = item.CustomerPlaceInfoClasses.Select(c => c.ClassId).FirstOrDefault(),
                GuildId = item.CustomerPlaceInfoGuilds.Select(g => g.GuildId).FirstOrDefault(),
                OwnershipTypeId = item.OwnershipTypeId, 
                Address = item.Address,
                Lng = item.Lang,
                Lat = item.Lat,
                IsHasLicense = item.HasLicense,
                IsWholeSeller = item.WholeSaler,
                Phone = item.Phone,
                PostalCode = item.PostalCode,
                IsConfirm = item.Confirm
            }).FirstOrDefaultAsync();

        if (result == null)
        {
            return null;
        }
        var resultDto = new ResultGetCustomerPlaceWithCustomerPlaceIdDto
        {
            CustomerPlaceInfoId = result.CustomerPlaceInfoId,
            CustomerId = result.CustomerId,
            Name = result.Name,
            NationalCode = result.NationalCode,
            EconomicCode = result.EconomicCode,
            RegisterCode = result.RegisterCode,
            RouteId = result.RouteId,
            AreaId = result.AreaId,
            CityId = result.CityId,
            ProvinceId = result.ProvinceId,
            CountryId = result.CountryId,
            Metrazh = result.Metrazh,
            ClassId = result.ClassId,
            GuildId = result.GuildId,
            OwnerShipType = ConvertOwnerShipIdToBool(result.OwnershipTypeId),
            Address = result.Address,
            Lng = result.Lng,
            Lat = result.Lat,
            IsHasLicense = result.IsHasLicense,
            IsWholeSeller = result.IsWholeSeller,
            Phone = result.Phone,
            PostalCode = result.PostalCode,
            IsConfirm = result.IsConfirm
        };
        return resultDto;
    }
    private bool ConvertOwnerShipIdToBool(Guid ownerShipId)
    {
        return _context.BaseInfos.Any(x => x.ID == ownerShipId && x.Name == "Owner");
    }
}