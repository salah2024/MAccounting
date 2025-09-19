using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowReceiverType;

public class GetWorkFollowReceiverTypeService: IGetWorkFollowReceiverTypeService
{
    private readonly IAppLogService _appLogService;
    public GetWorkFollowReceiverTypeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetWorkFollowReceiverTypeDto>> GetWorkFollowReceiverType()
    {
        try
        {
            string strMessage = "The list was returned correctly";
            List<ResultGetWorkFollowReceiverTypeDto> lstWorkFollowReceiverTypeDto = new List<ResultGetWorkFollowReceiverTypeDto>();
            lstWorkFollowReceiverTypeDto.Add(new ResultGetWorkFollowReceiverTypeDto
            {
                TypeId = 1,
                TypeName = "Role"
            });
            lstWorkFollowReceiverTypeDto.Add(new ResultGetWorkFollowReceiverTypeDto
            {
                TypeId = 2,
                TypeName = "User"
            });
            return new ResultDto<List<ResultGetWorkFollowReceiverTypeDto>>()
            {
                Data = lstWorkFollowReceiverTypeDto,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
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

            return new ResultDto<List<ResultGetWorkFollowReceiverTypeDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }
}