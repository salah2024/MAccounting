using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerPlaceMediaWithIdIraq;

public class GetCustomerPlaceMediaWithIdIraqService : IGetCustomerPlaceMediaWithIdIraqService
{
    private readonly IDataBaseContext _context;

    public GetCustomerPlaceMediaWithIdIraqService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultCustomerPlaceMediaWithIdIraqDto> GetCustomerPlaceMediaWithIdIraq(RequestCustomerPlaceMediaWithIdIraqDto Request)
    {
        var CustomerMedia = _context.CustomerPlaceMedias.Include(x => x.Media)
            .Where(x => x.MediaId == Request.CustomerPlaceMediaId).FirstOrDefault();
        string FilePath = CustomerMedia.Media.FilePath + "/" + CustomerMedia.Media.FileName;

        return new ResultDto<ResultCustomerPlaceMediaWithIdIraqDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultCustomerPlaceMediaWithIdIraqDto
            {
                ContentType = CustomerMedia.Media.ContentType,
                FilePath = FilePath
            }
        };

    }
}