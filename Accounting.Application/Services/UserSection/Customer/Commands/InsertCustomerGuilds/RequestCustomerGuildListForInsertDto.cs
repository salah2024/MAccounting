namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerGuilds;

public class RequestCustomerGuildListForInsertDto
{
    public List<Guid> lstGuildId { get; set; }
    public Guid UserId { get; set; }
}