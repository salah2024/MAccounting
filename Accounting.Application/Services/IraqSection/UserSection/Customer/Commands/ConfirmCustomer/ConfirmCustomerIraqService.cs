using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Senders.Sms;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ConfirmCustomer;

public class ConfirmCustomerIraqService(IDataBaseContext context , IApplicationUserManager userManager) : IConfirmCustomerIraqService
{
    private readonly IDataBaseContext _context = context;
    private readonly IApplicationUserManager _userManager = userManager;

    public async Task<ResultDto> ConfirmCustomerIraqAsync(RequestConfirmCustomerIraqDto customerId)
    {
        var result = new ResultDto();

       
        if (string.IsNullOrEmpty(customerId.CustomerId))
        {
            result.Message = ConstantKeys.InvalidCustomerId;
            return result;
        }

        var findCustomer = await _userManager.FindByIdAsync(customerId.CustomerId);
        if (findCustomer == null)
        {
            result.Message = ConstantKeys.UserNotFound;
            return result;
        }

        if (string.IsNullOrEmpty(findCustomer.PhoneNumber))
        {
            result.Message = ConstantKeys.MobileNotInsert;
            return result;
        }

        Random random = new Random();
        int randomNumber = random.Next(100000, 1000000);

        // تغییر وضعیت تایید و تنظیم نام کاربری
        findCustomer.IsConfirm = !findCustomer.IsConfirm;
        findCustomer.UserName = findCustomer.PhoneNumber.TrimStart('0');

        // بررسی و اضافه کردن رمز عبور
        if (!await _userManager.HasPasswordAsync(findCustomer))
        {
            await _userManager.AddPasswordAsync(findCustomer, randomNumber.ToString());
        }

        
        await _context.SaveChangesAsync();

        
        if (findCustomer.IsConfirm)
        {
            KaveNegar.SendUserNameAndPassword(findCustomer.PhoneNumber, "SendUserNameAndPassword", findCustomer.UserName, randomNumber.ToString());
        }

        
        result.IsSuccess = true;
        result.Message = ConstantKeys.UserConfirmedSuccessfully;

        return result;
    }

}