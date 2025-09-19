using Accounting.Application.Interface.UserSection.User.Commands.DeleteMultipleUsersByAdmin;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Application.Interface.DateTimeSection;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.UserSection.User.Commands.DeleteMultipleUsersByAdmin;

public class DeleteMultipleUsersByAdminService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteMultipleUsersByAdminService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto> DeleteMultipleUsersByAdmin(List<RequestDeleteMultipleUsersByAdminDto> reqFrm)
    {
        if (reqFrm.Count > 0)
        {
            List<Guid> lstUserId = reqFrm.Select(x => x.UserId).ToList();
            List<clsUserInfo> lstUsers = await _context.Users.Where(x => lstUserId.Contains(x.Id)).ToListAsync();
            var strMessage = "";

            foreach (var item in reqFrm)
            {
                var result = lstUsers.Find(x => x.Id == item.UserId); //await _context.Users.FindAsync(item.UserId);
                if (result != null)
                {
                    bool blnHasSellFactor = await _context.SellFactors.AnyAsync(x => x.BuyerId == item.UserId);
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

                    bool blnHasStorehouseReceipt = await _context.StoreHouseReceipts.AnyAsync(x => x.UserInfoId == item.UserId);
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

                    bool blnHasDocument = await _context.DocumentDetailses.AnyAsync(x => x.UserInfoId == item.UserId);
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
                    result.DeleterId = _userId;
                    result.RemoveDateTime = _now;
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
            Message = ConstantKeys.ListErrorMessageOccurred //"The list is empty"
        };
    }
}