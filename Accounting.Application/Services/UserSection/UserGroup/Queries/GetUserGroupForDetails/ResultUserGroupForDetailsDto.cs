namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetUserGroupForDetails;

public class ResultUserGroupForDetailsDto
{
    public string Name { get; set; }
    public string Color { get; set; }
    public string Description { get; set; }
    public Guid? ParentId { get; set; }
}