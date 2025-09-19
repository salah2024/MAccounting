namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildMedia;

public class ResultGetAllGuildMediaDto
{
    public Guid GuildMediaId { get; set; }
    public Guid GuildId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }

}