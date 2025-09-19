using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;

public class RequestGetAllUserGroupSelectedInAccountingHeadUserGroupDto
{
    public Guid AccountingHeadId { get; set; }
    public string? Filter { get; set; }
}
