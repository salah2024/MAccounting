namespace Accounting.Application.Services.Store.User.RegisterUser.Commands;

public class ResultConfirmCodeForRegisterUserDto
{
    public string PhoneNumber { get; set; }
    public string ConfirmCode { get; set; }
}