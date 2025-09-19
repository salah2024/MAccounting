namespace Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;

public class ResultGetAllUsersWithUserGroupForAutoDocDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public bool IsUser { get; set; }
    public List<RolesForAllUsersAutoDocDto> lstRoles { get; set; }
    public List<Guid> lstGroups { get; set; }
}


public class RolesForAllUsersAutoDocDto
{
    public Guid RoleId { get; set; }
    public string RoleName { get; set; }
}
