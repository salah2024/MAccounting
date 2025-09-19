namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllUsersWithUserGroupForSellFactor;

public class ResultGetAllUsersWithUserGroupForSellFactorDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public bool IsUser { get; set; }
    public List<Guid> lstRoles { get; set; }
    public List<Guid> lstGroups { get; set; }
}