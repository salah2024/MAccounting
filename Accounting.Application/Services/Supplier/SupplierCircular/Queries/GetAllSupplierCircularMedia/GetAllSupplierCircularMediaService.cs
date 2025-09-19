using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;

public class GetAllSupplierCircularMediaService(IDataBaseContext context) : IGetAllSupplierCircularMediaService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<List<ResultGetAllSupplierCircularMediaDto>>> GetAllSupplierCircularMedia(RequestGetAllSupplierCircularMediaDto request)
    {
        List<ResultGetAllSupplierCircularMediaDto> result = await _context.SupplierCircularMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.SupplierCircularId == request.SupplierCircularId).Select(
                x => new ResultGetAllSupplierCircularMediaDto()
                {
                    SupplierCircularMediaId = x.ID,
                    SupplierCircularId = request.SupplierCircularId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.ContentType,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToListAsync();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllSupplierCircularMediaDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
        };
    }
}