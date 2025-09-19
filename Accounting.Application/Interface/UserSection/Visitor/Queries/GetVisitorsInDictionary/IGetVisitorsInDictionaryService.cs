using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorsInDictionary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorsInDictionary;
public interface IGetVisitorsInDictionaryService
{
    Task<Dictionary<Guid, string>> ExecuteAsync(RequestGetVisitorsInDictionaryDto request);
}

