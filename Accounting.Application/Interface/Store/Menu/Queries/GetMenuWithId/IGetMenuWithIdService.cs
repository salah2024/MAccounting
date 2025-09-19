using Accounting.Application.Services.Store.Menu.Queries.GetMenuWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetMenuWithId;

public interface IGetMenuWithIdService
{
    ResultDto<ResultMenuDto> GetMenuWithId(RequestMenuDto Request);
}