using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelMediaWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelMediaWithId;

public class GetProductModelMediaWithIdService : IGetProductModelMediaWithIdService
{
    private readonly IDataBaseContext _context;

    public GetProductModelMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultProductModelMediaWithIdDto> GetProductModelMediaWithId(RequestProductModelMediaWithIdDto Request)
    {
        clsProductModelMedia ProductModelMedia = _context.ProductModelMedias.Include(x => x.Media).Where(x => x.ID == Request.ProductModelMediaId).FirstOrDefault();
        string FilePath = ProductModelMedia.Media.FilePath + "/" + ProductModelMedia.Media.FileName;


        return new ResultDto<ResultProductModelMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.FileReturnSuccessfully, // "the file was returned correctly",
            Data = new ResultProductModelMediaWithIdDto
            {
                ContentType = ProductModelMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}