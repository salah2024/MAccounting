using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Guilds;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerGuildsIraq;

public class InsertCustomerGuildsIraqService: IInsertCustomerGuildsIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertCustomerGuildsIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto InsertCustomerGuildIraq(RequestCustomerGuildListForInsertIraqDto Request)
    {
        try
        {
            Guid UserId = Request.UserId;
            var AllUserGuilds = _context.UserInfoGuildses.Where(x => x.UserInfoId == UserId).ToList();

            foreach (var item in AllUserGuilds)
            {
                item.IsDeleted = true;
                item.RemoveDateTime = DateTime.Now;
            }

            foreach (var item in Request.lstGuildId)
            {
                clsUserInfoGuilds userInGuild = new clsUserInfoGuilds()
                {
                    UserInfoId = UserId,
                    GuildsId = item,
                };
                _context.UserInfoGuildses.Add(userInGuild);
            }
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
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

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}