using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.UserSection.SendDebtSmsLog.Queries;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface ISendDebtSmsLogFacade
{
    IGetSendDebtSmsLogService GetSendDebtSmsLogService { get; }
}
