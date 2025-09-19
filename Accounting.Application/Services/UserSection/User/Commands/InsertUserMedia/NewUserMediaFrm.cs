using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.UserSection.User.Commands.InsertUserMedia;

public class NewUserMediaFrm
{
    public Guid UserInfoId { get; set; }
    public Guid MediaTypeId { get; set; }
    public string Description { get; set; }
    public List<IFormFile> File { get; set; }
}