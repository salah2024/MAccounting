using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.CheckMobileUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.User.Queries.CheckMobileUser;

public class CheckMobileUserService : ICheckMobileUserService
{
    private readonly IDataBaseContext _context;
    public CheckMobileUserService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto CheckMobileUser(UserCheckMobileFrm frmInputMobile)
    {
        try
        {
            var result = _context.Users.Any(u => u.PhoneNumber == frmInputMobile.Mobile);
            if (result)
            {
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = " شماره موبایل وارد شده قبلا در سیستم ثبت شده است"
                };

            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "شماره موبایل وارد شده قبلا در سیستم وجود ندارد"
                };
            }
        }
        catch (Exception)
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "Error"
            };
        }
    }
}