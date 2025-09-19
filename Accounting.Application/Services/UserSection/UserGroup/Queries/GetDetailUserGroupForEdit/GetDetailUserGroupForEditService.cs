using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetDetailUserGroupForEdit;

public class GetDetailUserGroupForEditService : IGetDetailUserGroupForEditService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetDetailUserGroupForEditService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetDetailUserGroupForEditDto> DetailUserGroupForEdit(RequestGetDetailUserGroupForEditDto requestGetDetailUserGroupForEdit)
    {
        try
        {
            var result = _context.UserGroups.Where(ug => ug.ID == requestGetDetailUserGroupForEdit.UserGroupId)
                .Select(
                    u => new ResultGetDetailUserGroupForEditDto()
                    {
                        UserGroupId = u.ID,
                        Name = u.Name,
                        Color = u.Color,
                        Description = u.Description,
                        ParentId = u.ParentId
                    }).FirstOrDefault();
            if (result!=null)
            {
                string strMessage = "The record found";
                return new ResultDto<ResultGetDetailUserGroupForEditDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = result
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultGetDetailUserGroupForEditDto>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultGetDetailUserGroupForEditDto()

                };
            }
        }
        catch(Exception ex)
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

            return new ResultDto<ResultGetDetailUserGroupForEditDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetDetailUserGroupForEditDto()
            };
        }
    }
}