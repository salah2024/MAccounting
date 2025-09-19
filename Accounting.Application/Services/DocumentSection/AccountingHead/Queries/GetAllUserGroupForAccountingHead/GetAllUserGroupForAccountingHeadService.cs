using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllUserGroupForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupWithSelectedForAccountingHead;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupForAccountingHead;

public class GetAllUserGroupForAccountingHeadService: IGetAllUserGroupForAccountingHeadService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllUserGroupForAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllUserGroupForAccountingHeadDto>> GetAllUserGroupForAccountingHead()
    {
        try
        {
            var qurGetAllUserGroup = _context.UserGroups.Select(u => new ResultGetAllUserGroupForAccountingHeadDto()
            {
                Name = u.Name,
                UserGroupId = u.ID,
                ParentId=u.ParentId
            }).AsQueryable();
            if (qurGetAllUserGroup.Count() > 0)
            {
                var result = qurGetAllUserGroup.ToList();
                return new ResultDto<List<ResultGetAllUserGroupForAccountingHeadDto>>()
                {
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    Data = result
                };
            }
            else
            {
                return new ResultDto<List<ResultGetAllUserGroupForAccountingHeadDto>>()
                {
                    IsSuccess = false,
                    Message = "An error occurred while listing",
                    Data = new List<ResultGetAllUserGroupForAccountingHeadDto>()
                };
            }
        }
        catch (Exception e)
        {
            string strMessage = "An error occurred while listing";
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = e.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<List<ResultGetAllUserGroupForAccountingHeadDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllUserGroupForAccountingHeadDto>()
            };
        }
    }
}