using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllRoleForWorkFollow;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllRoleForWorkFollow;

public class GetAllRoleForWorkFollowService: IGetAllRoleForWorkFollowService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllRoleForWorkFollowService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllRolesForWorkFollowDto>> GetAllRoleForWorkFollow()
    {
        try
        {
            int rowsCount = 0;
            var qryAllRole = _context.Roles.Select(p => new ResultAllRolesForWorkFollowDto()
            {
                Id = p.Id,
                Name = p.Name,
            }).AsQueryable();
            List<ResultAllRolesForWorkFollowDto> lstAllRoles = new List<ResultAllRolesForWorkFollowDto>();
            string strMessage = "The list was returned correctly";
            lstAllRoles = qryAllRole.ToList();
            return new ResultDto<List<ResultAllRolesForWorkFollowDto>>()
            {
                Data = lstAllRoles,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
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
            return new ResultDto<List<ResultAllRolesForWorkFollowDto>>()
            {
                Data = new List<ResultAllRolesForWorkFollowDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}