using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common;

namespace Accounting.Application.Services.IraqSection.UserSection.LoginUser;

public class ValidateUserLoginIraq
{
    public List<ValidatorCheck> CheckUserLoginFieldsIraq(UserLoginIraqFrm userLoginFrm)
    {
        ValidatorCheck validateUserLogin = new ValidatorCheck();
        List<ValidatorCheck> LstvalidateUserLogin = new List<ValidatorCheck>();
        if (userLoginFrm.UserName == null && userLoginFrm.Password == string.Empty)
        {
            validateUserLogin.FieldName = "نام کاربری";
            validateUserLogin.FieldDataBaseName = "UserName";
            validateUserLogin.FieldError = "نام کاربر را وارد نمایید";
            LstvalidateUserLogin.Add(validateUserLogin);

        }
        if (userLoginFrm.Password == null && userLoginFrm.Password == string.Empty)
        {
            validateUserLogin.FieldName = "کلمه عبور";
            validateUserLogin.FieldDataBaseName = "Password";
            validateUserLogin.FieldError = "کلمه عبور را وارد نمایید";
            LstvalidateUserLogin.Add(validateUserLogin);

        }
        return LstvalidateUserLogin;
    }
}