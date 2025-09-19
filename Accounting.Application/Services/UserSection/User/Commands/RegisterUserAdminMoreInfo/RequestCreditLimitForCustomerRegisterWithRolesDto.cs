using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;

public class RequestCreditLimitForCustomerRegisterWithRolesDto
{
    [Required]
    public decimal Amount { get; set; }
    //[Required]
    //public DateTime Date { get; set; }
    public bool IsCash { get; set; }

}