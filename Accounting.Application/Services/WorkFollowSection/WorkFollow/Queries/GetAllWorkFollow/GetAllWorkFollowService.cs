using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;

public class GetAllWorkFollowService: IGetAllWorkFollowService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllWorkFollowService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllWorkFollowDto>> GetAllWorkFollow(RequestGetAllWorkFollowDto Request)
    {
        try
        {
            var ResultWorkFollow = _context.WorkFollows
                .Where(x => x.WorkFollowTypeId == Request.WorkFollowTypeId)
                .Select(p => new ResultGetAllWorkFollowDto()
                {
                    WorkFollowName = p.WorkFollowType.Name,
                    Id = p.ID,
                    IsActive = p.WorkFollowActiveDeActiveDates.Where(x => x.EndDate == null).FirstOrDefault() != null ?
                        p.WorkFollowActiveDeActiveDates.Where(x => x.EndDate == null).FirstOrDefault().Status : false,
                    lstWorkFollowLevel = p.WorkFollowLevels.Select(x => new WorkFollowLevelForGetAllWorkFollowDto
                    {
                        Order = x.Order,
                        Receiver = x.ReceiverType == 1 ? " Role : " + x.Role.Name : x.ReceiverType == 2 ?
                            " User : " + x.User.FirstName + " " + x.User.LastName : null
                    }).OrderBy(x => x.Order).ToList()
                }).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllWorkFollowDto>>()
            {
                Data = ResultWorkFollow,
                IsSuccess = true,
                Message = strMessage,
                ListCount = ResultWorkFollow.Count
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

            return new ResultDto<List<ResultGetAllWorkFollowDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }
}