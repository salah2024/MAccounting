using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.DeleteProvinceCity;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Commands.DeleteProvinceCity;

public class DeleteProvinceCityService: IDeleteProvinceCityService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteProvinceCityService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteProvinceCity(RequestDeleteProvinceCityDto Request)
    {
        try
        {
            bool blnCheckUsedInProvinceCity = _context.ProvinceCities.Any(x => x.ParentId == Request.ProvinceCityId);
            bool blnCheckUsedInArea = _context.Areas.Any(x => x.ProvinceCityId == Request.ProvinceCityId);

            if (blnCheckUsedInProvinceCity || blnCheckUsedInArea)
            {
                string strMessage = "can not delete, this item used";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessage,
                };
            }

            var CurrentProvinceCity = _context.ProvinceCities.FirstOrDefault(x => x.ID == Request.ProvinceCityId);
            if (CurrentProvinceCity != null)
            {
                CurrentProvinceCity.IsDeleted = true;
                CurrentProvinceCity.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Delete was successful";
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
            string strMessage = "An error occurred while deleting";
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