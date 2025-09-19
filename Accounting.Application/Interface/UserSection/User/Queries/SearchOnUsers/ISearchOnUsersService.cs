using Accounting.Application.Services.UserSection.User.Queries.SearchOnUsers;

namespace Accounting.Application.Interface.UserSection.User.Queries.SearchOnUsers;

public interface ISearchOnUsersService
{
    /// <summary>
    /// جستجو روی کاربران
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<(List<ResultSearchOnUsersDto> Users, bool HasMore)> ExecuteAsync(RequestSearchOnUsersDto request);
}