using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetUserGroupForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetUserGroupForDetails;

public class GetUserGroupForDetailsService: IGetUserGroupForDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetUserGroupForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultUserGroupForDetailsDto> GetUserGroupForDetails(RequestUserGroupForDetailsDto Request)
    {
        try
        {
            var qryUserGroup = _context.Tasks.Where(x=>x.ID == Request.UserGroupId)
                .Select(p => new ResultUserGroupForDetailsDto()
                {
                    Name = p.Name,
                    Description = p.Description,
                    ParentId=p.ParentId
                }).AsQueryable();
            if (qryUserGroup.Count() != 0)
            {
                string strMessage = "The record found";
                ResultUserGroupForDetailsDto ResultUserGroup = qryUserGroup.FirstOrDefault();
                return new ResultDto<ResultUserGroupForDetailsDto>()
                {
                    Data = ResultUserGroup,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultUserGroupForDetailsDto>()
                {
                    Data = new ResultUserGroupForDetailsDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting Details";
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

            return new ResultDto<ResultUserGroupForDetailsDto>()
            {
                Data = new ResultUserGroupForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}