using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllUserGroupSelectedForAccountingHead;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupSelectedForAccountingHead;



public class GetAllUserGroupSelectedForAccountingHeadService: IGetAllUserGroupSelectedForAccountingHeadService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllUserGroupSelectedForAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllUserGroupSelectedForAccountingHeadDto>> GetAllUserGroupSelectedForAccountingHead(RequestGetAllUserGroupSelectedForAccountingHeadDto request)
    {
        try
        {
            var result = _context.AccountingHeadUserGroups.Where(u => u.AccountingHeadId == request.AccountingHeadId)
                .Include(i => i.UserGroup).Select(x =>
                    new ResultGetAllUserGroupSelectedForAccountingHeadDto()
                    {
                        Name = x.UserGroup.Name,
                        UserGroupId = x.UserGroup.ID
                    }).ToList();
            return new ResultDto<List<ResultGetAllUserGroupSelectedForAccountingHeadDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while listing";
            LoggedSave loggedSave = new LoggedSave(_appLogService);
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

            return new ResultDto<List<ResultGetAllUserGroupSelectedForAccountingHeadDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllUserGroupSelectedForAccountingHeadDto>()
            };
        }

    }
}