using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetAllBrandMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrandMedia;

public class GetAllBrandMediaService(IDataBaseContext context) : IGetAllBrandMediaService
{
    private readonly IDataBaseContext _context = context;

    public ResultDto<List<ResultGetAllBrandMediaDto>> GetAllBrandMedia(RequestGetAllBrandMediaDto request)
    {
        List<ResultGetAllBrandMediaDto> result = _context.BrandMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.BrandId == request.BrandId).Select(
                x => new ResultGetAllBrandMediaDto()
                {
                    BrandMediaId = x.ID,
                    BrandId = request.BrandId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.ContentType,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToList();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllBrandMediaDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
        };
    }
}