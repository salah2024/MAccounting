using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;

public class GetSupplierInfoWithUserInfoIdService(IDataBaseContext context) : IGetSupplierInfoWithUserInfoIdService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<ResultGetSupplierInfoWithUserInfoIdDto>> GetSupplierInfoWithUserInfoId(RequestGetSupplierInfoWithUserInfoIdDto request)
    {
        ResultGetSupplierInfoWithUserInfoIdDto CustomerPlaceInfo = await _context.SupplierInfoses.Include(x => x.supplierInfoAddresses)
            .ThenInclude(x => x.UserFromOtherCallNumber)
            .Where(x => x.UserInfoId == request.UserInfoId)
            .Select(x => new ResultGetSupplierInfoWithUserInfoIdDto()
            {
                ID = x.ID,
                BrandId = x.BrandId,
                IsLegal = x.IsLegal,
                RegisterCode = x.RegisterCode,
                NationalCode = x.NationalCode,
                EconomicCode = x.EconomicCode,
                lstUserInfoOtherCallNumbers = x.supplierInfoAddresses.Select(p => new OtherCallNumbersForGetSupplierInfo
                {
                    Address = p.Address,
                    Description = p.Description,
                    Phone = p.Phone,
                    UserFromOtherCallNumberId = p.UserFromOtherCallNumberId,
                    PostInPlaceTypeId = p.UserFromOtherCallNumber.PostId,
                    Name = p.UserFromOtherCallNumber.Name,
                    CustomerPlaceInfoId = p.UserFromOtherCallNumber.CustomerPlaceInfoId
                }).ToList(),
            }).FirstOrDefaultAsync();

        return new ResultDto<ResultGetSupplierInfoWithUserInfoIdDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = CustomerPlaceInfo,
            ListCount = 1
        };
    }
}