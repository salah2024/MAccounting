using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceMedia;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;

public class GetAllCustomerPlaceMediaIraqService : IGetAllCustomerPlaceMediaIraqService
{
    private readonly IDataBaseContext _context;

    public GetAllCustomerPlaceMediaIraqService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllCustomerPlaceMediaIraqDto>> GetAllCustomerPlaceMediaIraq(RequestGetAllCustomerPlaceMediaIraqDto request)
    {
        List<ResultGetAllCustomerPlaceMediaIraqDto> result = _context.CustomerPlaceMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.CustomerPlaceId == request.CustomerPlaceId).Select(
                x => new ResultGetAllCustomerPlaceMediaIraqDto()
                {
                    CustomerPlaceId = request.CustomerPlaceId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.MediaType.Name,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetAllCustomerPlaceMediaIraqDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = result,
            ListCount = result.Count()
        };
    }
}