using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.SendDebtSmsLog.Queries;
using Accounting.Application.Interface.UserSection.User.Queries.SearchOnUsers;
using Accounting.Application.Services.UserSection.SendDebtSmsLog.Queries.GetSendDebtSmsLog;
using Accounting.Application.Services.UserSection.User.Queries.SearchOnUsers;
using Microsoft.EntityFrameworkCore.Storage;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class SendDebtSmsLogFacade(
    IDataBaseContext context,
    IDateTimeService dateTimeService) : ISendDebtSmsLogFacade
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IGetSendDebtSmsLogService? _getSendDebtSmsLogService;
    public IGetSendDebtSmsLogService GetSendDebtSmsLogService => _getSendDebtSmsLogService ??= new GetSendDebtSmsLogService(_context, _dateTimeService);
}
