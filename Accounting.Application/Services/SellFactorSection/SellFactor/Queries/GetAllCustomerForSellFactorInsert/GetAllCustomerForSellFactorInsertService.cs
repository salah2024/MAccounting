using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCustomerForSellFactorInsert;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCustomerForSellFactorInsert;

public class GetAllCustomerForSellFactorInsertService(IDataBaseContext context) : IGetAllCustomerForSellFactorInsertService
{
    private IDataBaseContext _context = context;
    public ResultDto<List<ResultGetAllCustomerForSellFactorInsertDto>> GetAllCustomerForSellFactorInsert()
    {
        Guid roleId = _context.Roles.FirstOrDefault(r => r.Name.ToLower() == "customer").Id;
        List<ResultGetAllCustomerForSellFactorInsertDto> result = _context.UserInRoles.Include(u => u.UserInfo)
            .Where(i => i.RoleId == roleId).Select(item => new ResultGetAllCustomerForSellFactorInsertDto()
            {
                UserId = item.UserInfo.Id,
                FullName = item.UserInfo.FirstName + " " + item.UserInfo.LastName,
            }).ToList();
        return new ResultDto<List<ResultGetAllCustomerForSellFactorInsertDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"the list was return correctly",
            Data = result
        };
    }
}