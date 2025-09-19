using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;

public class ChangeParentOfCostCenterService: IChangeParentOfCostCenterService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public ChangeParentOfCostCenterService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto changeParentOfCostCenterService(RequestChangeParentOfCostCenterDto request)
    {
        try
        {
            var result = _context.CostCenters.Find(request.Id);
            if (result != null )
            {
                if (result.ParentId != request.ParentId)
                {
                    result.ParentId = request.ParentId;
                    _context.SaveChanges();
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = "Update is success",

                    };
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "new ParentId equal With old ParentId"

                    };
                }
                    
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "id is not valid",

                };
            }
        }
        catch(Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = ex.Message;
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Information,
                ApplicationName = "Information"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage,

            };
        }

            
    }
}