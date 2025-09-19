using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Application.Interface.DateTimeSection;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteMultipleCustomerByAdminIraq;

public class DeleteMultipleCustomerByAdminIraqService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteMultipleCustomerByAdminIraqService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto> DeleteMultipleCustomerByAdminIraq(List<RequestDeleteMultipleCustomerByAdminIraqDto> reqFrm)
    {
        if (reqFrm.Count > 0)
        {
            List<Guid> lstUserId = reqFrm.Select(x => x.CustomerId).ToList();
            List<clsUserInfo> lstUsers = await _context.Users.Where(x => lstUserId.Contains(x.Id)).ToListAsync();
            var strMessage = "";

            foreach (var item in reqFrm)
            {
                var result = lstUsers.Find(x => x.Id == item.CustomerId); //_context.Users.Find(item.CustomerId);
                if (result != null)
                {
                    bool blnHasSellFactor = await _context.SellFactors.AnyAsync(x => x.BuyerId == item.CustomerId);
                    if (blnHasSellFactor)
                    {
                        string strMessageHasSellFactor = "Can Not Delete " +
                            result.FirstName + " " + result.LastName + ", has SellFactor";
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = strMessageHasSellFactor,
                        };
                    }

                    bool blnHasStorehouseReceipt = await _context.StoreHouseReceipts.AnyAsync(x => x.UserInfoId == item.CustomerId);
                    if (blnHasStorehouseReceipt)
                    {
                        string strMessageHasStorehouseReceipt = "Can Not Delete " +
                            result.FirstName + " " + result.LastName + ", has StorehouseReceipt";
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = strMessageHasStorehouseReceipt,
                        };
                    }

                    bool blnHasDocument = await _context.DocumentDetailses.AnyAsync(x => x.UserInfoId == item.CustomerId);
                    if (blnHasDocument)
                    {
                        string strMessageHasDocument = "Can Not Delete " +
                            result.FirstName + " " + result.LastName + ", has Document";
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = strMessageHasDocument,
                        };
                    }

                    result.IsDeleted = true;
                    result.RemoveDateTime = _now;
                    result.DeleterId = _userId;
                }

            }
            await _context.SaveChangesAsync();
            strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }

        return new ResultDto()
        {
            IsSuccess = false,
            Message = ConstantKeys.ListEmpty //"The list is empty"
        };
    }
}