using Accounting.Application.Interface.Application.Users.Queries.GetAllVisitorRegistrationStatistics;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Accounting.Application.Services.Application.Users.Queries.GetAllVisitorRegistrationStatistics;

public class GetAllVisitorRegistrationStatisticsService(
    IDataBaseContext context)
    : IGetAllVisitorRegistrationStatisticsService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultGetAllVisitorRegistrationStatisticsDto> ExecuteAsync(RequestGetAllVisitorRegistrationStatisticsDto request)
    {
        var visitorRoleId = ConstantKeys.VisitorRoleId;
        var customerRoleId = ConstantKeys.CustomerRoleId;
        var startDate = request.StartDate?.ToDateTime(TimeOnly.MinValue);
        var endDate = request.EndDate?.ToDateTime(TimeOnly.MaxValue);

        var result = await _context.Users
            .Where(x => x.UserInRoles.Any(ur => ur.RoleId == visitorRoleId))
            .Select(x => new
            {
                x.Id,
                FullName = x.FirstName + " " + x.LastName,
                RegistrationCount = _context.Users
                    .Where(u => !startDate.HasValue || u.InsertDateTime >= startDate)
                    .Where(u => !endDate.HasValue || u.InsertDateTime <= endDate)
                    .Where(u => u.UserInRoles.Any(ur => ur.RoleId == customerRoleId))
                    .Count(u => u.CreatorId == x.Id)
            })
            .OrderBy(x => x.RegistrationCount)
            .ToListAsync();
        return new ResultGetAllVisitorRegistrationStatisticsDto
        {
            RegistrationCount = result.Select(x => x.RegistrationCount).ToList(),
            FullNames = result.Select(x => x.FullName).ToList(),
            Ids = result.Select(x => x.Id).ToList()
        };
    }
}