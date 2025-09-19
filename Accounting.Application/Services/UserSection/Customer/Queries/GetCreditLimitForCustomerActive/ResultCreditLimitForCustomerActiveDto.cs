namespace Accounting.Application.Services.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;

public class ResultCreditLimitForCustomerActiveDto
{
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public bool IsCash { get; set; }

}