using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.UpdateProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Commands.UpdateProvinceCity;

public class UpdateProvinceCityService: IUpdateProvinceCityService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateProvinceCityService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto UpdateProvinceCity(UpdateProvinceCityFrm Request)
    {
        try
        {
            var CurrentProvinceCity = _context.ProvinceCities.FirstOrDefault(x => x.ID == Request.ProvinceCityId);
            if (CurrentProvinceCity != null)
            {
                CurrentProvinceCity.Name = Request.Name;
                CurrentProvinceCity.Des = Request.Des;
                CurrentProvinceCity.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Update was successful";
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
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

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}