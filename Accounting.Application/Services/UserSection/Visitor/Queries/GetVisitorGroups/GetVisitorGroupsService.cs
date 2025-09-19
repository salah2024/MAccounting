using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorGroups;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorGroups;

public class GetVisitorGroupsService: IGetVisitorGroupsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetVisitorGroupsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultVisitorGroupsDto>> GetVisitorGroups(RequestVisitorGroupsDto Request)
    {
        try
        {
            List<ResultVisitorGroupsDto> ResultUserInfoUserGroups = _context.UserInfoUserGroups
                .Include(x => x.UserGroup).Where(x => x.UserInfoId == Request.VisitorId)
                .Select(p => new ResultVisitorGroupsDto()
                {
                    GroupId = p.UserGroup.ID,
                    GroupName = p.UserGroup.Name,
                    Description = p.UserGroup.Description,
                }).ToList();

            return new ResultDto<List<ResultVisitorGroupsDto>>()
            {
                Data = ResultUserInfoUserGroups,
                IsSuccess = true,
                Message = "The list was returned correctly",
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while listing";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<List<ResultVisitorGroupsDto>>()
            {
                Data = new List<ResultVisitorGroupsDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}