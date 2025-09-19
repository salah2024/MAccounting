using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetMediaTypeForBrandMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;

public class GetMediaTypeForSupplierCircularMediaService(IDataBaseContext context) : IGetMediaTypeForSupplierCircularMediaService
{
    private IDataBaseContext _context = context;

    public async Task<ResultDto<List<ResultMediaTypeForSupplierCircularMediaDto>>> GetMediaTypeForSupplierCircularMedia()
    {
        var BaseInfo = await _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "mediatype").Select(x => new ResultMediaTypeForSupplierCircularMediaDto()
        {
            Id = x.ID,
            Name = x.Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToListAsync();

        return new ResultDto<List<ResultMediaTypeForSupplierCircularMediaDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };

    }
}