using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUser;

public class RegisterUserService : IRegisterUserService
{
    private readonly IDataBaseContext _context;
    public RegisterUserService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultWithValidationDto<ResultRegisterUserDto> RegisterUser(UserRegisterFrm userRegister)
    {
        ValidateUserRegister validateUserRegister = new ValidateUserRegister();
        List<ValidatorCheck> lstValidatorCheck = validateUserRegister.CheckUserFields(userRegister);
        if (lstValidatorCheck.Count != 0)
        {
            return new ResultWithValidationDto<ResultRegisterUserDto>
            {
                IsSuccess = false,
                Message = "",
                Data = new ResultRegisterUserDto(),
                Errors = lstValidatorCheck,
            };
        }
        else
        {
            clsUserInfo user = new clsUserInfo
            {
                FirstName= userRegister.FirstName,
                LastName= userRegister.LastName,
                Email= userRegister.Email,
                DisplayName= userRegister.DisplayName,
                BirthDate= userRegister.BirthDate,
                PhoneNumber= userRegister.Mobile,
                NationalCode= userRegister.NationalCode,
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            Guid UserId = user.Id;

            return new ResultWithValidationDto<ResultRegisterUserDto>
            {
                IsSuccess = true,
                Message = "ثبت نام کاربر با موفقیت انجام گرفت",
                Data = new ResultRegisterUserDto
                {
                    UserId = UserId
                },
                Errors = new List<ValidatorCheck>(),
            };
        }
    }
}