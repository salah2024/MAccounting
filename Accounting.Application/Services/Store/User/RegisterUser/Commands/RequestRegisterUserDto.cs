using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Store.User.RegisterUser.Commands;

public class RequestRegisterUserDto
{
    [Required]
    [RegularExpression("^09[\\d]{9}")]
    public string PhoneNumber { get; set; }
}