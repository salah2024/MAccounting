using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;

public class GetSupplierCircularMediaWithIdService(IDataBaseContext context) : IGetSupplierCircularMediaWithIdService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<ResultSupplierCircularMediaWithIdDto>> GetSupplierCircularMediaWithId(RequestSupplierCircularMediaWithIdDto Request)
    {
        clsSupplierCircularMedia SupplierCircularMedia = await _context.SupplierCircularMedias.Include(x => x.Media).Where(x => x.ID == Request.SupplierCircularMediaId).FirstOrDefaultAsync();
        if (SupplierCircularMedia == null)
        {
            return new ResultDto<ResultSupplierCircularMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound, //"the data not found",
                Data = null
            };
        }
        string FilePath = SupplierCircularMedia.Media.FilePath + "/" + SupplierCircularMedia.Media.FileName;

        return new ResultDto<ResultSupplierCircularMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.FileReturnSuccessfully, //"the file was returned correctly",
            Data = new ResultSupplierCircularMediaWithIdDto
            {
                ContentType = SupplierCircularMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}