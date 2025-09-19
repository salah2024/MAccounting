using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGuilds;

public class GetCustomerGuildsService: IGetCustomerGuildsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCustomerGuildsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultCustomerGuildsDto>> GetCustomerGuilds(RequestCustomerGuildsDto Request)
    {
        try
        {
            var ResultGuilds = _context.UserInfoGuildses.Include(x => x.Guilds).Where(x => x.UserInfoId == Request.CustomerId)
                .Select(p => new ResultCustomerGuildsDto()
                {
                    GuildId = p.Guilds.ID,
                    GuildName = p.Guilds.Name,
                    Description = p.Guilds.Description,
                }).ToList();
            return new ResultDto<List<ResultCustomerGuildsDto>>()
            {
                Data = ResultGuilds,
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

            return new ResultDto<List<ResultCustomerGuildsDto>>()
            {
                Data = new List<ResultCustomerGuildsDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}