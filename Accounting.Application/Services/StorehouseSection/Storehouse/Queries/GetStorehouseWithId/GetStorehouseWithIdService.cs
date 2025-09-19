using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;

public class GetStorehouseWithIdService: IGetStorehouseWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetStorehouseWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public Guid GetCountryId (Guid ProvinceId)
    {
        return ProvinceId = _context.ProvinceCities.FirstOrDefault(x => x.ID == ProvinceId).ID;
    }
    public ResultDto<ResultGetStorehouseWithIdDto> GetStorehouseWithId(RequestGetStorehouseWithIdDto Request)
    {
        try
        {
            ResultGetStorehouseWithIdDto ResultGetStorehouseWithId = _context.Storehouses.Include(x => x.StorehouseAddress)
                .ThenInclude(x => x.Route).ThenInclude(x => x.Area).ThenInclude(x => x.ProvinceCity)
                .Where(x => x.ID == Request.StorehouseId)
                .Select(x => new ResultGetStorehouseWithIdDto()
                {
                    Name = x.Name,
                    Description = x.Description,
                    Code = x.Code,
                    Address = x.StorehouseAddress.Address,
                    RouteId = x.StorehouseAddress.RouteId,
                    AreaId = x.StorehouseAddress.Route.AreaId,
                    CityId = x.StorehouseAddress.Route.Area.ProvinceCityId,
                    ProvinceId = x.StorehouseAddress.Route.Area.ProvinceCity.ParentId,
                    CountryId = _context.ProvinceCities.FirstOrDefault(xx => xx.ID == x.StorehouseAddress.Route.Area.ProvinceCity.ParentId).ParentId,
                    Lang = x.StorehouseAddress.Lang,
                    Lat = x.StorehouseAddress.Lat,
                    Tel = x.StorehouseAddress.Tel,
                    PostalCode = x.StorehouseAddress.PostalCode
                }).FirstOrDefault();
            string strMessage = "The record found";
            return new ResultDto<ResultGetStorehouseWithIdDto>()
            {
                Data = ResultGetStorehouseWithId,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting record info";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultGetStorehouseWithIdDto>()
            {
                Data = new ResultGetStorehouseWithIdDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}