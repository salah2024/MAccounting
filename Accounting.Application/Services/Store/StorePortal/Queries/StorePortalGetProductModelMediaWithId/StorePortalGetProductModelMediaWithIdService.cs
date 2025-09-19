using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.StorePortal.Queries.StorePortalGetProductModelMediaWithId;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.StorePortal.Queries.StorePortalGetProductModelMediaWithId;
public class StorePortalGetProductModelMediaWithIdService : IStorePortalGetProductModelMediaWithIdService
{
    private readonly IDataBaseContext _context;

    public StorePortalGetProductModelMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultStorePortalProductModelMediaWithIdDto> StorePortalGetProductModelMediaWithId(RequestStorePortalProductModelMediaWithIdDto Request)
    {
        clsProductModelMedia ProductModelMedia = _context.ProductModelMedias.Include(x => x.Media).Where(x => x.ID == Request.ProductModelMediaId).FirstOrDefault();
        if (ProductModelMedia == null)
        {
            return new ResultDto<ResultStorePortalProductModelMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = "the data not found",
                Data = null
            };
        }
        string FilePath = ProductModelMedia.Media.FilePath + "/" + ProductModelMedia.Media.FileName;
        return new ResultDto<ResultStorePortalProductModelMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultStorePortalProductModelMediaWithIdDto
            {
                ContentType = ProductModelMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}
