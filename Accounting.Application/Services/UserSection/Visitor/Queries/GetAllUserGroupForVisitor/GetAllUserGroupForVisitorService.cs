using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;

public class GetAllUserGroupForVisitorService: IGetAllUserGroupForVisitorService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllUserGroupForVisitorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllUserGroupForVisitorDto>> GetAllUserGroupForVisitor()
    {
        try
        {
            List<ResultGetAllUserGroupForVisitorDto> lstResultGetAllUserGroupForComboDto = _context.UserGroups.Select(x =>
                new ResultGetAllUserGroupForVisitorDto()
                {
                    VisitorGroupId = x.ID,
                    Name = x.Name,
                    ParentId=x.ParentId,
                    IsNode = !_context.UserGroups.Any(xx => xx.ParentId == x.ID),
                }).ToList();

            string strMessage = "The list was returned correctly";

            return new ResultDto<List<ResultGetAllUserGroupForVisitorDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = lstResultGetAllUserGroupForComboDto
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

            return new ResultDto<List<ResultGetAllUserGroupForVisitorDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllUserGroupForVisitorDto>()
            };
        }
    }
}