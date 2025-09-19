using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllProductModelMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModelMedia;

public class GetAllProductModelMediaService : IGetAllProductModelMediaService
{
    private readonly IDataBaseContext _context;

    public GetAllProductModelMediaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllProductModelMediaDto>> GetAllProductModelMedia(RequestGetAllProductModelMediaDto request)
    {
        List<ResultGetAllProductModelMediaDto> result = _context.ProductModelMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.ProductModelId == request.ProductModelId).Select(
                x => new ResultGetAllProductModelMediaDto()
                {
                    ProductModelMediaId = x.ID,
                    ProductModelId = request.ProductModelId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.MediaType.Name,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath
                }).ToList();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllProductModelMediaDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
        };
    }
}