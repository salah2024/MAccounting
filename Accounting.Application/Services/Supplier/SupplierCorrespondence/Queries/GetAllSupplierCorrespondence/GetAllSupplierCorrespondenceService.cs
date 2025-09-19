using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;

public class GetAllSupplierCorrespondenceService(IDataBaseContext context) : IGetAllSupplierCorrespondenceService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllSupplierCorrespondenceDto>>> GetAllSupplierCorrespondence(RequestGetAllSupplierCorrespondenceFrm request)
    {
        List<ResultGetAllSupplierCorrespondenceDto> SupplierCorrespondence = await _context.SupplierCorrespondences.Include(x => x.SupplierInfo).ThenInclude(x => x.UserInfo)
            .Where(x => x.SupplierInfoId == request.SupplierId)
            .Select(x => new ResultGetAllSupplierCorrespondenceDto()
            {
                Id = x.ID,
                SupplierName = x.SupplierInfo.UserInfo.UserName + " " + x.SupplierInfo.UserInfo.LastName,
                UserFromOtherCallNumberId = x.UserFromOtherCallNumberId,
                UserFromOtherCallNumberName = x.CustomerPlaceInfoOtherCallNumber.Name,
                UserFullName = x.UserFullName,
                Dialog = x.Dialog
            }).ToListAsync();

        return new ResultDto<List<ResultGetAllSupplierCorrespondenceDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = SupplierCorrespondence,
            ListCount = SupplierCorrespondence.Count()
        };
    }
}