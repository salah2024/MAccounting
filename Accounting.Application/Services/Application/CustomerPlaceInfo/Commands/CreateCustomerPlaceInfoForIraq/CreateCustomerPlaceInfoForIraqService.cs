using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.PlaceManagement;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.CreateCustomerPlaceInfoForIraq;

public class CreateCustomerPlaceInfoForIraqService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService) : ICreateCustomerPlaceInfoForIraqService
{
    public async Task<ResultDto<ResultCreateCustomerPlaceInfoForIraqDto>> ExecuteAsync(RequestCreateCustomerPlaceInfoForIraqDto request)
    {
        var ownerShipId = context.BaseInfos.Where(x => x.BaseInfoType.Name == "OwnerShipType")
            .Where(x => x.Name == "Rental")
            .Select(x => x.ID)
            .First();
        var result = new ResultDto<ResultCreateCustomerPlaceInfoForIraqDto>();
        var currentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        var customerPlaceInfoToAdd = new clsCustomerPlaceInfo()
        {
            UserInfoId = currentUserId,
            CreatorId = currentUserId,
            InsertDateTime = dateTimeService.GetDateTimeNow(),
            Lang = request.Latitude,
            Lat = request.Latitude,
            Name = request.Title,
            RouteId = context.Routes.Select(x=>x.ID).First(),
            Address = string.Empty,
            PostalCode = "-1",
            Phone = string.Empty,
            OwnershipTypeId =  ownerShipId
        };
        context.CustomerPlaceInfo.Add(customerPlaceInfoToAdd);
        await context.SaveChangesAsync();

        result.IsSuccess = true;
        return result;
    }
}