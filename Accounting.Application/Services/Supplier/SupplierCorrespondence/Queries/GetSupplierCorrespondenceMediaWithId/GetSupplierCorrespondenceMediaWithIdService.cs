using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetSupplierCorrespondenceMediaWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetSupplierCorrespondenceMediaWithId;

public class GetSupplierCorrespondenceMediaWithIdService(IDataBaseContext context) : IGetSupplierCorrespondenceMediaWithIdService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<ResultSupplierCorrespondenceMediaWithIdDto>> GetSupplierCorrespondenceMediaWithId(RequestSupplierCorrespondenceMediaWithIdDto Request)
    {
        clsSupplierCorrespondenceMedia SupplierCorrespondenceMedia = await _context.SupplierCorrespondenceMedias.Include(x => x.Media).Where(x => x.ID == Request.SupplierCorrespondenceMediaId).FirstOrDefaultAsync();
        if (SupplierCorrespondenceMedia == null)
        {
            return new ResultDto<ResultSupplierCorrespondenceMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound, //"the data not found",
                Data = null
            };
        }
        string FilePath = SupplierCorrespondenceMedia.Media.FilePath + "/" + SupplierCorrespondenceMedia.Media.FileName;

        return new ResultDto<ResultSupplierCorrespondenceMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.FileReturnSuccessfully, //"the file was returned correctly",
            Data = new ResultSupplierCorrespondenceMediaWithIdDto
            {
                ContentType = SupplierCorrespondenceMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}