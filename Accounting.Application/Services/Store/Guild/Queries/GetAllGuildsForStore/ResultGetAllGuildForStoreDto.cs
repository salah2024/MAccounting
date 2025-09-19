using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Store.Guild.Queries.GetAllGuildsForStore;

public class ResultGetAllGuildForStoreDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Order { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
}
