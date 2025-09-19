using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularWithId;

public class GetCircularWithIdService(IDataBaseContext context) : IGetCircularWithIdService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<ResultGetCircularWithIdDto>> GetCircularWithId(RequestGetCircularWithIdDto Request)
    {
        var Circular = await _context.Circulars.Select(
                x => new ResultGetCircularWithIdDto()
                {
                    Id = x.ID,
                    CategoryId = x.CategoryId,
                    ProductModelId = x.ProductModelId,
                    ReceiverId = x.ReceiverId,
                    SupplierCircularId = x.SupplierCircularId,
                }).FirstOrDefaultAsync(x => x.Id == Request.Id);

        return new ResultDto<ResultGetCircularWithIdDto>
        {
            IsSuccess = true,
            Data = Circular,
            Message = ConstantKeys.RecordFound
        };
    }
}