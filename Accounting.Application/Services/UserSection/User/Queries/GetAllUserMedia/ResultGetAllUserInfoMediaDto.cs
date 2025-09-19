namespace Accounting.Application.Services.UserSection.User.Queries.GetAllUserMedia;

public class ResultGetAllUserInfoMediaDto
{
    public Guid UserInfoId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }
}