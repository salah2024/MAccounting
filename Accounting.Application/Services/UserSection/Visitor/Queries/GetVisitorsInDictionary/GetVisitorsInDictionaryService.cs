using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorsInDictionary;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorsInDictionary;
public class GetVisitorsInDictionaryService(IDataBaseContext context) : IGetVisitorsInDictionaryService
{
    private readonly IDataBaseContext _context = context;
    public Task<Dictionary<Guid, string>> ExecuteAsync(RequestGetVisitorsInDictionaryDto request)
    {
        var visitorRoleId = ConstantKeys.VisitorRoleId;
        var term = request.Term.Trim();
        return _context.Users.Where(x => x.UserInRoles.Any(ur => ur.RoleId == visitorRoleId))
            .Where(x => (x.FirstName + " " + x.LastName).Contains(term))
            .ToDictionaryAsync(x => x.Id, x => x.FirstName + " " + x.LastName);
    }
}
