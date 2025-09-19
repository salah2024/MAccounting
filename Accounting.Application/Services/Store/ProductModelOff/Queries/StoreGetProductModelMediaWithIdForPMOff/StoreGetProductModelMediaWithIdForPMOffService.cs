using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetProductModelMediaWithIdForPMOff;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetProductModelMediaWithIdForPMOff;

public class StoreGetProductModelMediaWithIdForPMOffService : IStoreGetProductModelMediaWithIdForPMOffService
{
    private readonly IDataBaseContext _context;

    public StoreGetProductModelMediaWithIdForPMOffService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultStoreGetProductModelMediaWithIdForPMOffDto> GetProductModelMediaWithIdForPMOff(RequestStoreGetProductModelMediaWithIdForPMOffDto Request)
    {
        clsProductModelMedia ProductModelMedia = _context.ProductModelMedias.Include(x => x.Media).Where(x => x.ID == Request.ProductModelMediaId).FirstOrDefault();
        if (ProductModelMedia == null)
        {
            return new ResultDto<ResultStoreGetProductModelMediaWithIdForPMOffDto>()
            {
                IsSuccess = false,
                Message = "receive data is invalid",
                Data = new ResultStoreGetProductModelMediaWithIdForPMOffDto()
            };

        }
        string FilePath = ProductModelMedia.Media.FilePath + "/" + ProductModelMedia.Media.FileName;

        return new ResultDto<ResultStoreGetProductModelMediaWithIdForPMOffDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultStoreGetProductModelMediaWithIdForPMOffDto
            {
                ContentType = ProductModelMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}