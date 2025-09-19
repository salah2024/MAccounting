using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetMediaTypeForSupplierCorrespondenceMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetMediaTypeForSupplierCorrespondenceMedia;

public class GetMediaTypeForSupplierCorrespondenceMediaService(IDataBaseContext context) : IGetMediaTypeForSupplierCorrespondenceMediaService
{
    private IDataBaseContext _context = context;

    public async Task<ResultDto<List<ResultMediaTypeForSupplierCorrespondenceMediaDto>>> GetMediaTypeForSupplierCorrespondenceMedia()
    {
        var BaseInfo = await _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "mediatype").Select(x => new ResultMediaTypeForSupplierCorrespondenceMediaDto()
        {
            Id = x.ID,
            Name = x.Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToListAsync();

        return new ResultDto<List<ResultMediaTypeForSupplierCorrespondenceMediaDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };

    }
}