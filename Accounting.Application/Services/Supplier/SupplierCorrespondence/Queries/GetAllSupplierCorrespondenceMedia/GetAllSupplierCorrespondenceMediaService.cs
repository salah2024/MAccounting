using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;

public class GetAllSupplierCorrespondenceMediaService(IDataBaseContext context) : IGetAllSupplierCorrespondenceMediaService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<List<ResultGetAllSupplierCorrespondenceMediaDto>>> GetAllSupplierCorrespondenceMedia(RequestGetAllSupplierCorrespondenceMediaDto request)
    {
        List<ResultGetAllSupplierCorrespondenceMediaDto> result = await _context.SupplierCorrespondenceMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.SupplierCorrespondenceId == request.SupplierCorrespondenceId).Select(
                x => new ResultGetAllSupplierCorrespondenceMediaDto()
                {
                    SupplierCorrespondenceMediaId = x.ID,
                    SupplierCorrespondenceId = request.SupplierCorrespondenceId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.ContentType,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToListAsync();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllSupplierCorrespondenceMediaDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
        };
    }
}