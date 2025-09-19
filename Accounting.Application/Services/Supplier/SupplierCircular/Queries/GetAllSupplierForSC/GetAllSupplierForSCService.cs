using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;

public class GetAllSupplierForSCService(IDataBaseContext context) : IGetAllSupplierForSCService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllSupplierForSCDto>>> GetAllSupplierForSC()
    {
        List<ResultGetAllSupplierForSCDto> Suppliers = await _context.SupplierInfoses.Include(x => x.UserInfo).Include(x => x.Brand)
            .Select(x => new ResultGetAllSupplierForSCDto()
            {
                Id = x.ID,
                UserInfoId = x.UserInfoId,
                BrandId = x.BrandId,
                Name = x.UserInfo.FirstName + " " + x.UserInfo.LastName,
                BrandName = x.Brand.Name
            }).ToListAsync();

        return new ResultDto<List<ResultGetAllSupplierForSCDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = Suppliers,
            ListCount = Suppliers.Count()
        };
    }
}