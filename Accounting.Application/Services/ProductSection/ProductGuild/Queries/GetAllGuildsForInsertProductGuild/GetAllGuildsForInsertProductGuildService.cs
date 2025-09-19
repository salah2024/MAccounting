using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductGuild.Queries.GetAllGuildsForInsertProductGuild;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductGuild.Queries.GetAllGuildsForInsertProductGuild;

public class GetAllGuildsForInsertProductGuildService: IGetAllGuildsForInsertProductGuildService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllGuildsForInsertProductGuildService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllGuildsForInsertProductGuildDto>> GetAllGuildsForInsertProductGuild()
    {
        try
        {
            int rowsCount = 0;
            var qryAllRole = _context.Guilds.Select(p => new ResultAllGuildsForInsertProductGuildDto()
            {
                Id = p.ID,
                Name = p.Name,
            }).AsQueryable();
            List<ResultAllGuildsForInsertProductGuildDto> lstAllGuilds = new List<ResultAllGuildsForInsertProductGuildDto>();
            string strMessage = "The list was returned correctly";
            lstAllGuilds = qryAllRole.ToList();
            return new ResultDto<List<ResultAllGuildsForInsertProductGuildDto>>()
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

            return new ResultDto<List<ResultAllGuildsForInsertProductGuildDto>>()
            {
                Data = new List<ResultAllGuildsForInsertProductGuildDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}