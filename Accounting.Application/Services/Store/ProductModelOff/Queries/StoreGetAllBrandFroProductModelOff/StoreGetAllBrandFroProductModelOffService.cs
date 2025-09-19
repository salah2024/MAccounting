using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllBrandFroProductModelOff;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllBrandFroProductModelOff;

public class StoreGetAllBrandFroProductModelOffService: IStoreGetAllBrandFroProductModelOffService
{
    private IDataBaseContext _context;
    public StoreGetAllBrandFroProductModelOffService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultBrandsForProductModelOffDto>> StoreGetAllBrandFroProductModelOff()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "brand")
            .Select(x => new ResultBrandsForProductModelOffDto()
            {
                Id = x.ID,
                Name = x.Name,
                Order = x.Order
            }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultBrandsForProductModelOffDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}