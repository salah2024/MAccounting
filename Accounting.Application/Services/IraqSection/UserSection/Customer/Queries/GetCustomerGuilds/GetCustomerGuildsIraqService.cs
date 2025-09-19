using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerGuildsIraq;

public class GetCustomerGuildsIraqService: IGetCustomerGuildsIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCustomerGuildsIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultCustomerGuildsIraqDto>> GetCustomerGuildsIraq(RequestCustomerGuildsIraqDto Request)
    {
        try
        {
            var ResultGuilds = _context.UserInfoGuildses.Include(x => x.Guilds).Where(x => x.UserInfoId == Request.CustomerId)
                .Select(p => new ResultCustomerGuildsIraqDto()
                {
                    GuildId = p.Guilds.ID,
                    GuildName = p.Guilds.Name,
                    Description = p.Guilds.Description,
                }).ToList();
            return new ResultDto<List<ResultCustomerGuildsIraqDto>>()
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

            return new ResultDto<List<ResultCustomerGuildsIraqDto>>()
            {
                Data = new List<ResultCustomerGuildsIraqDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}