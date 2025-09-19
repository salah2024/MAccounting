using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;

public class GetCustomerPlaceInfoForSupplierTaskService(IDataBaseContext context) : IGetCustomerPlaceInfoForSupplierTaskService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetCustomerPlaceInfoForSupplierTaskDto>>> GetCustomerPlaceInfoForSupplierTask(RequestGetCustomerPlaceInfoForSupplierTaskDto request)
    {
        List<ResultGetCustomerPlaceInfoForSupplierTaskDto> CustomerPlaceInfo = await _context.CustomerPlaceInfo
            .Where(x => x.UserInfoId == request.UserInfoId)
            .Select(x => new ResultGetCustomerPlaceInfoForSupplierTaskDto()
            {
                ID = x.ID,
                Name = x.Name
            }).ToListAsync();

        return new ResultDto<List<ResultGetCustomerPlaceInfoForSupplierTaskDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = CustomerPlaceInfo,
            ListCount = CustomerPlaceInfo.Count()
        };
    }
}