using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllGuildsForVisitor;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllGuildsForVisitor;

public class GetAllGuildsForVisitorService: IGetAllGuildsForVisitorService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllGuildsForVisitorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllGuildsForVisitorDto>> GetAllGuildsForVisitor()
    {
        try
        {
            int rowsCount = 0;
            var qryAllRole = _context.Guilds.Select(p => new ResultAllGuildsForVisitorDto()
            {
                Id = p.ID,
                Name = p.Name,
            }).AsQueryable();
            List<ResultAllGuildsForVisitorDto> lstAllGuilds = new List<ResultAllGuildsForVisitorDto>();
            string strMessage = "The list was returned correctly";
            lstAllGuilds = qryAllRole.ToList();
            return new ResultDto<List<ResultAllGuildsForVisitorDto>>()
            {
                Data = lstAllGuilds,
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

            return new ResultDto<List<ResultAllGuildsForVisitorDto>>()
            {
                Data = new List<ResultAllGuildsForVisitorDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}