namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerGuilds;

public class RequestCustomerGuildListForInsertIraqDto
{
    public List<Guid> lstGuildId { get; set; }
    public Guid UserId { get; set; }
}