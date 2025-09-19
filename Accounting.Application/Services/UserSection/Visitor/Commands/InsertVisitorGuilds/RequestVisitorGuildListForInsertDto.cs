namespace Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorGuilds;

public class RequestVisitorGuildListForInsertDto
{
    public List<Guid> lstGuildId { get; set; }
    public Guid VisitorId { get; set; }
}