using Accounting.Application.Interface.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;

public class GetCustomerPlaceRacoWithCustomerPlaceIdService(IDataBaseContext context)
    : IGetCustomerPlaceRacoWithCustomerPlaceIdService
{
    public async Task<ResultGetCustomerPlaceRacoWithCustomerPlaceIdDto> ExecuteAsync(RequestGetCustomerPlaceRacoWithCustomerPlaceIdDto request)
    {
        var result = await context.CustomerPlaceInfo
            .Where(c => c.ID == request.CustomerPlaceInfoId)
            .Select(item => new
            {
                CustomerPlaceInfoId = item.ID,
                CustomerId = item.UserInfoId,
                Name = item.Name,
                Metrazh = item.Metrazh,
                ClassId = item.CustomerPlaceInfoClasses.Select(c => c.ClassId).FirstOrDefault(),
                GuildId = item.CustomerPlaceInfoGuilds.Select(g => g.GuildId).FirstOrDefault(),
                Address = item.Address,
                Lng = item.Lang,
                Lat = item.Lat,
                IsConfirm = item.Confirm
            }).FirstAsync();
        var resultDto = new ResultGetCustomerPlaceRacoWithCustomerPlaceIdDto()
        {
            CustomerPlaceInfoId = result.CustomerPlaceInfoId,
            CustomerId = result.CustomerId,
            Name = result.Name,
            Metrazh = result.Metrazh,
            ClassId = result.ClassId,
            GuildId = result.GuildId,
            Address = result.Address,
            Lng = result.Lng,
            Lat = result.Lat,
            IsConfirm = result.IsConfirm
        };
        return resultDto;
    }
}