using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.StorePortal.Queries.StorePortalGetBrandMediaWithId;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.StorePortal.Queries.StorePortalGetBrandMediaWithId;

public class StorePortalGetBrandMediaWithIdService: IStorePortalGetBrandMediaWithIdService
{
    private readonly IDataBaseContext _context;

    public StorePortalGetBrandMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultStorePortalBrandMediaWithIdDto> StorePortalGetBrandMediaWithId(RequestStorePortalBrandMediaWithIdDto Request)
    {
        clsBrandMedia BrandMedia = _context.BrandMedias.Include(x => x.Media).Where(x => x.ID == Request.BrandMediaId).FirstOrDefault();
        if (BrandMedia == null)
        {
            return new ResultDto<ResultStorePortalBrandMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = "the data not found",
                Data = null
            };
        }
        string FilePath = BrandMedia.Media.FilePath + "/" + BrandMedia.Media.FileName;
        return new ResultDto<ResultStorePortalBrandMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultStorePortalBrandMediaWithIdDto
            {
                ContentType = BrandMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}
