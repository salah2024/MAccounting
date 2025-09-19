using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetMediaTypeForCustomerMediaIraq;

public class GetMediaTypeForCustomerMediaIraqService : IGetMediaTypeForCustomerMediaIraqService
{
    private IDataBaseContext _context;

    public GetMediaTypeForCustomerMediaIraqService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultMediaTypeForCustomerMediaIraqDto>> GetMediaTypeForCustomerMediaIraq()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "mediatype").Select(x => new ResultMediaTypeForCustomerMediaIraqDto()
        {
            Id = x.ID,
            Name = x.Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultMediaTypeForCustomerMediaIraqDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}