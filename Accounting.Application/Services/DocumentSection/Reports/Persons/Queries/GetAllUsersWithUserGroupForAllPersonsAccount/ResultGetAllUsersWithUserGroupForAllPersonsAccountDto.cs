namespace Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllUsersWithUserGroupForAllPersonsAccount;

public class ResultGetAllUsersWithUserGroupForAllPersonsAccountDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public bool IsUser { get; set; }
    public List<RolesForAllUsersAllPersonsAccountDto> lstRoles { get; set; }
    public List<Guid> lstGroups { get; set; }
}


public class RolesForAllUsersAllPersonsAccountDto
{
    public Guid RoleId { get; set; }
    public string RoleName { get; set; }
}
