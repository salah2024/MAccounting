using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertNewRequestCreditLimitForCustomer;

public class RequestCreditLimitForCustomerDto
{
    [Required]
    public decimal Amount { get; set; }
    //[Required]
    //public DateTime Date { get; set; }
    public bool IsCash { get; set; }
}