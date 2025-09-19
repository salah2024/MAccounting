using Accounting.Application.Services.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;

public interface IGetAllUserGroupSelectedInAccountingHeadUserGroupService
{
    ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>>
        GetAllUserGroupSelectedInAccountingHeadUserGroup(RequestGetAllUserGroupSelectedInAccountingHeadUserGroupDto Request);
}
