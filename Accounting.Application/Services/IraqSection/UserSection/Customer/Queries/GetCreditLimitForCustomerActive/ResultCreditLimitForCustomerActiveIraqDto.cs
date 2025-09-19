namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCreditLimitForCustomerActive;

public class ResultCreditLimitForCustomerActiveIraqDto
{
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public bool IsCash { get; set; }

}