using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Order.Queries.StoreGetProductModelMediaWithId;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.Order.Queries.StoreGetProductModelMediaWithId;

public class StoreGetProductModelMediaWithIdService: IStoreGetProductModelMediaWithIdService
{
    private readonly IDataBaseContext _context;

    public StoreGetProductModelMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultStoreGetProductModelMediaWithIdDto> StoreGetProductModelMediaWithId(RequestStoreGetProductModelMediaWithIdDto Request)
    {
        clsProductModelMedia ProductModelMedia = _context.ProductModelMedias.Include(x => x.Media).Where(x => x.ID == Request.ProductModelMediaId).FirstOrDefault();
        ResultStoreGetProductModelMediaWithIdDto ResultData = new ResultStoreGetProductModelMediaWithIdDto();
        bool blnSuccess = false;
        if (ProductModelMedia != null)
        {
            string FilePath = ProductModelMedia.Media.FilePath + "/" + ProductModelMedia.Media.FileName;
            ResultData = new ResultStoreGetProductModelMediaWithIdDto
            {
                ContentType = ProductModelMedia.Media.ContentType,
                FilePath = FilePath
            };
            blnSuccess = true;
        }

        return new ResultDto<ResultStoreGetProductModelMediaWithIdDto>()
        {
            IsSuccess = blnSuccess,
            Message = "the file was returned correctly",
            Data = ResultData
        };
    }
}