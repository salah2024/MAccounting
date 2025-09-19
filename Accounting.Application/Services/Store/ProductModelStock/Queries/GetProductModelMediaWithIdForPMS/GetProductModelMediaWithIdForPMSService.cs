using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetProductModelMediaWithIdForPMS;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetProductModelMediaWithIdForPMS;

public class GetProductModelMediaWithIdForPMSService: IGetProductModelMediaWithIdForPMSService
{
    private readonly IDataBaseContext _context;

    public GetProductModelMediaWithIdForPMSService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetProductModelMediaWithIdForPMSDto> GetProductModelMediaWithIdForPMS(RequestGetProductModelMediaWithIdForPMSDto Request)
    {
        clsProductModelMedia ProductModelMedia = _context.ProductModelMedias.Include(x => x.Media).Where(x => x.ID == Request.ProductModelMediaId).FirstOrDefault();
        string FilePath = ProductModelMedia.Media.FilePath + "/" + ProductModelMedia.Media.FileName;

        return new ResultDto<ResultGetProductModelMediaWithIdForPMSDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultGetProductModelMediaWithIdForPMSDto
            {
                ContentType = ProductModelMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}