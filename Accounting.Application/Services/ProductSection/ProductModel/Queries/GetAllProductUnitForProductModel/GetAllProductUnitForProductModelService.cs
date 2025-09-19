using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllProductUnitForProductModel;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductUnitForProductModel;

public partial class GetAllProductUnitForProductModelService(IDataBaseContext context) : IGetAllProductUnitForProductModelService
{
    private IDataBaseContext _context = context;
    public ResultDto<List<ResultGetAllProductUnitForProductModelDto>> GetAllProductUnitForProductModel()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "productunit")
            .Select(x => new ResultGetAllProductUnitForProductModelDto()
            {
                Id = x.ID,
                Name = x.Name,
                Order = x.Order
            }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetAllProductUnitForProductModelDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly,//"The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}