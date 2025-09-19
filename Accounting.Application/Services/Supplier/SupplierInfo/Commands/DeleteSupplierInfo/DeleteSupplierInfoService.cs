using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.DeleteSupplierInfo;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Commands.DeleteSupplierInfo;

public class DeleteSupplierInfoService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteSupplierInfoService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public async Task<ResultDto> DeleteSupplierInfo(RequestDeleteSupplierInfoDto request)
    {
        var result = await _context.SupplierInfoses.Include(x => x.supplierInfoAddresses).FirstOrDefaultAsync(a => a.UserInfoId == request.UserInfoId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = _now;
            result.DeleterId = _userId;

            foreach (var item in result.supplierInfoAddresses)
            {
                item.IsDeleted = true;
                item.RemoveDateTime = _now;
                item.DeleterId = _userId;
            }
            _context.SaveChanges();

            string strMessage = ConstantKeys.DeleteDoneSuccessfully;// "Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;// "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}