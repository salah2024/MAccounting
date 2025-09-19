using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomers;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId;
using Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Function;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.Customer.Queries.GetAllCustomers;

public class GetAllCustomersForAppService(
    IDataBaseContext context) : IGetAllCustomersForAppService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<List<ResultGetAllCustomersForAppDto>>> ExecuteAsync(RequestGetAllCustomersForApplicationDto request)
    {
        var customerRoleId = ConstantKeys.CustomerRoleId;
        var result = new ResultDto<List<ResultGetAllCustomersForAppDto>>
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly
        };

        var query = _context.Users.AsNoTracking()
            .Where(x => x.UserInRoles.Any(ur => ur.RoleId == customerRoleId))
            .AsQueryable();
        // بیشترین بدهی
        if (request.SortBy == SortBy.MostDebt)
        {
            query = query.OrderBy(x => x.TotalCredit - x.TotalDebt);
        }
        // بیشترین بستانکاری
        else if (request.SortBy == SortBy.MostCredit)
        {
            query = query.OrderByDescending(x => x.TotalCredit - x.TotalDebt);
        }
        // کمترین بدهی
        else if (request.SortBy == SortBy.LeastDebt)
        {
            query = query.OrderBy(x=> x.Status == BalanceStatus.Debtor)
                .ThenBy(x => x.TotalDebt - x.TotalCredit);
        }
        // کمترین بستانکاری
        else if (request.SortBy == SortBy.LeastCredit)
        {
            query = query.OrderByDescending(x => x.TotalDebt - x.TotalCredit);
        }
        var searchTerm = request.SearchTerm?.Trim();
        if (searchTerm is { Length: >= 3 })
        {
            query = query.Where(b => (b.FirstName + " " + b.LastName).Contains(searchTerm) ||
                                     b.PhoneNumber.Contains(searchTerm) ||
                                     b.NationalCode.Contains(searchTerm));
        }

        var paginationResult = await query.GenericPaginationAsync(request.Pagination);
        result.Data = await paginationResult.Query.Select(s => new ResultGetAllCustomersForAppDto()
            {
                FullName = s.FirstName + " " + s.LastName,
                PhoneNumber = s.PhoneNumber!,
                BalanceStatus = s.Status,
                CreditBalance = s.TotalCredit - s.TotalDebt
            }).ToListAsync();
        result.ListCount = paginationResult.ItemsCount;
        return result;
    }
}