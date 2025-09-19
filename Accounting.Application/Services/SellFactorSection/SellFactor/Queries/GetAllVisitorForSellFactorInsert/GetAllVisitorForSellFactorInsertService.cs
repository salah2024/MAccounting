using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllVisitorForSellFactorInsert;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllVisitorForSellFactorInsert;

public class GetAllVisitorForSellFactorInsertService : IGetAllVisitorForSellFactorInsertService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllVisitorForSellFactorInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllVisitorForSellFactorInsertDto>> GetAllVisitorForSellFactorInsert()
    {
        Guid roleId = _context.Roles.FirstOrDefault(r => r.Name.ToLower() == "visitor").Id;
        var result = _context.UserInRoles.Include(u => u.UserInfo).Where(i => i.RoleId == roleId).Select(item =>
            new ResultGetAllVisitorForSellFactorInsertDto()
            {
                UserId = item.UserInfo.Id,
                ///نام و نام خانوادگی بهم بچسبند
                FullName = item.UserInfo.FirstName + " " + item.UserInfo.LastName
            }).ToList();
        return new ResultDto<List<ResultGetAllVisitorForSellFactorInsertDto>>()
        {
            IsSuccess = true,
            Message = "the list was return correctly",
            Data = result
        };
    }
}