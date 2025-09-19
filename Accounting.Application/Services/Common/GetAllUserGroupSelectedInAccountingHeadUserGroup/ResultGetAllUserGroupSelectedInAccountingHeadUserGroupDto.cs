using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;

public class ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public bool IsUser { get; set; }
    public List<Guid> lstGroups { get; set; }
}
