using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.ViewProvinceCityDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.ViewProvinceCityDetails;

public class ViewProvinceCityDetailsService: IViewProvinceCityDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ViewProvinceCityDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultProvinceCityForDetailsDto> ViewProvinceCityDetails(RequestProvinceCityForDetailsDto Request)
    {
        try
        {
            var qryProvinceCity = _context.ProvinceCities.Where(x=>x.ID == Request.ProvinceCityId)
                .Select(p => new ResultProvinceCityForDetailsDto()
                {
                    Name = p.Name,
                    Des = p.Des,
                }).AsQueryable();
            if (qryProvinceCity.Count() != 0)
            {
                string strMessage = "The record found";
                ResultProvinceCityForDetailsDto ResultProvinceCity = qryProvinceCity.FirstOrDefault();
                return new ResultDto<ResultProvinceCityForDetailsDto>()
                {
                    Data = ResultProvinceCity,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultProvinceCityForDetailsDto>()
                {
                    Data = new ResultProvinceCityForDetailsDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting Details";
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

            return new ResultDto<ResultProvinceCityForDetailsDto>()
            {
                Data = new ResultProvinceCityForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}