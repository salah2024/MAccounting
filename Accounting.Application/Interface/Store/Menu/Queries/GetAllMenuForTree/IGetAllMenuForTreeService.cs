using Accounting.Application.Services.Store.Menu.Queries.GetAllMenuForTree;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetAllMenuForTree;

public interface IGetAllMenuForTreeService
{
    ResultDto<List<ResultGetAllMenuForTreeDto>> GetAllMenuForTree(ResultGetTokenDto resultGetTokenDto);
}