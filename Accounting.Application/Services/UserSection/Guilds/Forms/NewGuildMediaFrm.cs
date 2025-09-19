using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.Guilds.Forms;

public class NewGuildMediaFrm
{
    public Guid GuildId { get; set; }
    public Guid MediaType { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}