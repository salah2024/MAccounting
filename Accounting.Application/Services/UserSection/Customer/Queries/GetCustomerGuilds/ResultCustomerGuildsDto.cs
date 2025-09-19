namespace Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGuilds;

public class ResultCustomerGuildsDto
{
    public Guid GuildId { get; set; }
    public string GuildName { get; set; }
    public string? Description { get; set; }
}