using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;

public class ChangeProvinceCityPriorityService : IChangeProvinceCityPriorityService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ChangeProvinceCityPriorityService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto ChangeProvinceCityPriority(RequestProvinceCityChangePriorityDto Request)
    {
        try
        {
            string strMessage = "";
            bool blnIsSuccess = true;
            if (Request.UpDown.ToLower() == "up")
            {
                var CurrentProvinceCity = _context.ProvinceCities
                    .FirstOrDefault(x => x.ID == Request.ProvinceCityChangePriorityId);
                var FirstProvinceCityPriorityInCurrent = _context.ProvinceCities.OrderBy(x => x.Priority).FirstOrDefault(x => x.ParentId == CurrentProvinceCity.ParentId);
                int intCurrentPriority = CurrentProvinceCity.Priority;
                if (intCurrentPriority == FirstProvinceCityPriorityInCurrent.Priority)
                {
                    strMessage = "Unable to move, is the first record";//"قادر به جابجایی نمیباشد، اولین رکورد میباشد";
                    blnIsSuccess =false;
                }
                else
                {
                    var ProvinceCity = _context.ProvinceCities
                        .OrderByDescending(x => x.Priority).FirstOrDefault(x => x.Priority < intCurrentPriority
                            && x.ParentId == CurrentProvinceCity.ParentId);
                    int intNewProvinceCity = ProvinceCity.Priority;
                    if (ProvinceCity != null)
                    {
                        ProvinceCity.Priority = intCurrentPriority;
                        CurrentProvinceCity.Priority = intNewProvinceCity;
                        _context.SaveChanges();
                    }
                    strMessage = "The selected record was moved correctly"; //"رکورد انتخابی بدرستی جابجا گردید";
                    blnIsSuccess = true;
                    /////////////
                    /////////////
                }
                return new ResultDto
                {
                    IsSuccess = blnIsSuccess,
                    Message = strMessage,
                };
            }
            else
            {
                var CurrentProvinceCity = _context.ProvinceCities
                    .FirstOrDefault(x => x.ID == Request.ProvinceCityChangePriorityId);
                int intCurrentPriority = CurrentProvinceCity.Priority;
                var LastProvinceCityPriorityInCurrent = _context.ProvinceCities.OrderByDescending(x => x.Priority).FirstOrDefault(x => x.ParentId == CurrentProvinceCity.ParentId);
                if (intCurrentPriority == LastProvinceCityPriorityInCurrent.Priority)
                {
                    strMessage = "Unable to move, last record";//"قادر به جابجایی نمیباشد، آخرین رکورد میباشد";
                    blnIsSuccess = false;
                }
                else
                {
                    var ProvinceCity = _context.ProvinceCities
                        .OrderBy(x => x.Priority).FirstOrDefault(x => x.Priority > intCurrentPriority
                                                                      && x.ParentId == CurrentProvinceCity.ParentId);
                    int intNewProvinceCity = ProvinceCity.Priority;
                    if (ProvinceCity != null)
                    {
                        ProvinceCity.Priority = intCurrentPriority;
                        CurrentProvinceCity.Priority = intNewProvinceCity;
                        _context.SaveChanges();
                    }
                    strMessage = "The selected record was moved correctly";//"رکورد انتخابی بدرستی جابجا گردید";
                    blnIsSuccess = true;
                    /////////////
                    /////////////
                }
                return new ResultDto
                {
                    IsSuccess = blnIsSuccess,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while change priority";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}