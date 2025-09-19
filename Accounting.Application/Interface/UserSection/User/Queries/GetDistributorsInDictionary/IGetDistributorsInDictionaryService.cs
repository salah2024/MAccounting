using Accounting.Application.Services.UserSection.User.Queries.GetDistributorsInDictionary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetDistributorsInDictionary;

/// <summary>
/// گرفتن تمامی توزیع کننده ها به صورت دیکشنری
/// </summary>
public interface IGetDistributorsInDictionaryService
{
    Task<Dictionary<Guid, string>> ExecuteAsync(RequestGetDistributorsInDictionaryDto request);
}
