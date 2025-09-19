using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertNewRequestCreditLimitForCustomerIraq;

public class RequestCreditLimitForCustomerIraqDto
{
    [Required]
    public decimal Amount { get; set; }
    //[Required]
    //public DateTime Date { get; set; }
    public bool IsCash { get; set; }
}