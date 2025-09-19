using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;

public class GetWorkFollowWithIdService: IGetWorkFollowWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetWorkFollowWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultWorkFollowWithIdDto> GetWorkFollowWithId(RequestWorkFollowWithIdDto Request)
    {
        try
        {
            var qryWorkFollow = _context.WorkFollows.Where(x => x.ID == Request.WorkFollowId)
                .Select(x => new ResultWorkFollowWithIdDto()
                {
                    WorkFollowName = x.WorkFollowType.Name,
                    lstWorkFollowLevel = x.WorkFollowLevels.Select(p => new WorkFollowLevelForWorkFollowWithIdDto
                    {
                        UserReceiverId = p.UserReceiverId,
                        RoleReceiverId = p.RoleReceiverId,
                        ReceiverType=p.ReceiverType,
                        Order = p.Order,
                        Receiver = p.Role != null ? " Role : " + p.Role.Name : p.User != null ?
                            " User : " + p.User.FirstName + " " + p.User.LastName : null
                    }).ToList()
                }).AsQueryable();
            if (qryWorkFollow.Count() != 0)
            {
                string strMessage = "The record found";
                ResultWorkFollowWithIdDto ResultBaseInfo = qryWorkFollow.FirstOrDefault();
                return new ResultDto<ResultWorkFollowWithIdDto>()
                {
                    Data = ResultBaseInfo,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultWorkFollowWithIdDto>()
                {
                    Data = new ResultWorkFollowWithIdDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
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

            return new ResultDto<ResultWorkFollowWithIdDto>()
            {
                Data = new ResultWorkFollowWithIdDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}