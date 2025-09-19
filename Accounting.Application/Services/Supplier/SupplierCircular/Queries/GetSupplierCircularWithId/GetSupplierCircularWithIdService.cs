using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;

public class GetSupplierCircularWithIdService(IDataBaseContext context) : IGetSupplierCircularWithIdService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<ResultGetSupplierCircularWithIdDto>> GetSupplierCircularWithId(RequestGetSupplierCircularWithIdDto request)
    {
        ResultGetSupplierCircularWithIdDto SupplierCircular = await _context.SupplierCirculars.Where(x => x.ID == request.SupplierCircularId)
            .Select(x => new ResultGetSupplierCircularWithIdDto()
            {
                Id = x.ID,
                SupplierInfoId = x.SupplierInfoId,
                Topic = x.Topic,
                Description = x.Description,
            }).FirstOrDefaultAsync();

        return new ResultDto<ResultGetSupplierCircularWithIdDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = SupplierCircular,
            ListCount = 1
        };
    }
}