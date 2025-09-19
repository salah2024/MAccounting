using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerPlaceId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerPlaceId;

public class GetFullNameCustomerWithCustomerPlaceIdService(IDataBaseContext context)
    : IGetFullNameCustomerWithCustomerPlaceIdService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<string>> GetFullNameCustomerWithCustomerPlaceIdAsync(Guid customerPlaceId)
    {
        var resultDto = new ResultDto<string>();
        var res = await _context.CustomerPlaceInfo
            .Where(cpi => cpi.ID == customerPlaceId)
            .Include(i => i.UserInfo)
            .Select(item => item.UserInfo.FirstName + " " + item.UserInfo.LastName).FirstOrDefaultAsync();
        resultDto.IsSuccess =true;
        resultDto.Message = ConstantKeys.ListMessageCorrectly;
        resultDto.Data = res;
        return resultDto;


    }
}