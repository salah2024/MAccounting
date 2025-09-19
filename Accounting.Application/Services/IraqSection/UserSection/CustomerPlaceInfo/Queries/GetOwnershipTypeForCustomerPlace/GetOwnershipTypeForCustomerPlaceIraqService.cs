using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetOwnershipTypeForCustomerPlace;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetOwnershipTypeForCustomerPlace;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetOwnershipTypeForCustomerPlaceIraq;

public class GetOwnershipTypeForCustomerPlaceIraqService : IGetOwnershipTypeForCustomerPlaceIraqService
{
    private IDataBaseContext _context;

    public GetOwnershipTypeForCustomerPlaceIraqService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultOwnershipTypeForCustomerPlaceIraqDto>> GetOwnershipTypeForCustomerPlaceIraq()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "ownershiptype")
            .Select(x => new ResultOwnershipTypeForCustomerPlaceIraqDto()
            {
                Id = x.ID,
                Name = x.Name,
                Order = x.Order
            }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultOwnershipTypeForCustomerPlaceIraqDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}