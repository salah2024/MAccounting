using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetBrandMediaWithId;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandMediaWithId;

public class GetBrandMediaWithIdService : IGetBrandMediaWithIdService
{
    private readonly IDataBaseContext _context;
    public GetBrandMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultBrandMediaWithIdDto> GetBrandMediaWithId(RequestBrandMediaWithIdDto Request)
    {
        clsBrandMedia BrandMedia = _context.BrandMedias.Include(x => x.Media).Where(x => x.ID == Request.BrandMediaId).FirstOrDefault();
        if (BrandMedia == null)
        {
            return new ResultDto<ResultBrandMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = "the data not found",
                Data = null
            };
        }
        string FilePath = BrandMedia.Media.FilePath + "/" + BrandMedia.Media.FileName;

        return new ResultDto<ResultBrandMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultBrandMediaWithIdDto
            {
                ContentType = BrandMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}