using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierForInsertSC;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierForInsertSC;

public class GetAllSupplierForInsertSCService(IDataBaseContext context) : IGetAllSupplierForInsertSCService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllSupplierForInsertSCDto>>> GetAllSupplierForInsertSC()
    {
        List<ResultGetAllSupplierForInsertSCDto> Suppliers = await _context.SupplierInfoses.Include(x => x.UserInfo).Include(x => x.Brand)
            .Select(x => new ResultGetAllSupplierForInsertSCDto()
            {
                Id = x.ID,
                UserInfoId = x.UserInfoId,
                BrandId = x.BrandId,
                Name = x.UserInfo.FirstName + " " + x.UserInfo.LastName,
                BrandName = x.Brand.Name
            }).ToListAsync();

        return new ResultDto<List<ResultGetAllSupplierForInsertSCDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = Suppliers,
            ListCount = Suppliers.Count()
        };
    }
}