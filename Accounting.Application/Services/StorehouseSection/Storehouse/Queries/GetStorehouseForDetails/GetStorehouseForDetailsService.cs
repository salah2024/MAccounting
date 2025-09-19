using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;

public class GetStorehouseForDetailsService: IGetStorehouseForDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetStorehouseForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultStorehouseForDetailsDto> GetStorehouseForDetails(RequestStorehouseForDetailsDto Request)
    {
        try
        {
            var qryStorehouse = _context.Storehouses.Include(x => x.StorehouseAddress).Where(x => x.ParentId == null)
                .Select(p => new ResultStorehouseForDetailsDto
                {
                    Code = p.Code,
                    Name = p.Name,
                    Description = p.Description,
                    Address = _context.Routes.Include(x => x.Area).ThenInclude(x => x.ProvinceCity).Where(x => x.ID == p.StorehouseAddress.RouteId)
                        .Select(R => new GetRouteNameForStorehouseDetailsDto
                        {
                            Name = R.Name + " - " + R.Area.Name + " - " + R.Area.ProvinceCity.Name,
                        }).FirstOrDefault().Name,
                    Lang = p.StorehouseAddress.Lang,
                    Lat = p.StorehouseAddress.Lat,
                    Tel = p.StorehouseAddress.Tel,
                    PostalCode = p.StorehouseAddress.PostalCode
                }).AsQueryable();
            if (qryStorehouse.Count() != 0)
            {
                ResultStorehouseForDetailsDto ResultBaseInfo = qryStorehouse.FirstOrDefault();
                string strMessage = "The record found";
                return new ResultDto<ResultStorehouseForDetailsDto>()
                {
                    Data = ResultBaseInfo,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultStorehouseForDetailsDto>()
                {
                    Data = new ResultStorehouseForDetailsDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting details";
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

            return new ResultDto<ResultStorehouseForDetailsDto>()
            {
                Data = new ResultStorehouseForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}