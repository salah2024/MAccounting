using Accounting.Application.Services.UserSection.User.Queries.GetDistributorsInDictionary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.UserSection.User.Queries.GetDriversInDictionary;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetDriversInDictionary;

/// <summary>
/// گرفتن تمامی راننده ها به صورت دیکشنری
/// </summary>
public interface IGetDriversInDictionaryService
{
    Task<Dictionary<Guid, string>> ExecuteAsync(RequestGetDriversInDictionaryDto request);
}
