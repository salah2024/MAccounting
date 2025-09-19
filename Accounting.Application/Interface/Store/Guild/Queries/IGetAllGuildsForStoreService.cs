using Accounting.Application.Services.Store.Guild.Queries.GetAllGuildsForStore;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Store.Guild.Queries;

public interface IGetAllGuildsForStoreService
{
    ResultDto<List<ResultGetAllGuildForStoreDto>> GetAllGuildForStore(AllGuildForStoreDto Request);
}
