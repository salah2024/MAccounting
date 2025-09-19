using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.SearchOnUsers;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Accounting.Application.Services.UserSection.User.Queries.SearchOnUsers;

public class SearchOnUsersService(IDataBaseContext context) : ISearchOnUsersService
{
    private readonly IDataBaseContext _context = context;

    public async Task<(List<ResultSearchOnUsersDto> Users, bool HasMore)> ExecuteAsync(RequestSearchOnUsersDto request)
    {
        const int pageSize = 20; // تعداد کاربران در هر صفحه

        var users = _context.Users
            .Where(x => x.PhoneNumber != null)
            .Where(u => (u.FirstName + " " + u.LastName).Contains(request.Query) || u.PhoneNumber!.Contains(request.Query))
            .OrderBy(x => x.FirstName + " " + x.LastName)
            .Select(u => new ResultSearchOnUsersDto
            {
                Id = u.Id,
                FullName = u.FirstName + " " + u.LastName + " " + u.PhoneNumber
            });
        var itemsCount = await users.LongCountAsync();
        if (request.Page < 1)
            request.Page = 1;
        var pagesCount = (int)Math.Ceiling(
            (decimal)itemsCount / pageSize
        );
        if (pagesCount <= 0)
            pagesCount = 1;
        if (request.Page > pagesCount)
            request.Page = pagesCount;
        var skip = (request.Page - 1) * pageSize;

        bool hasMore = pagesCount > request.Page;

        return (await users.Skip(skip).Take(pageSize).ToListAsync(), hasMore);
    }
}