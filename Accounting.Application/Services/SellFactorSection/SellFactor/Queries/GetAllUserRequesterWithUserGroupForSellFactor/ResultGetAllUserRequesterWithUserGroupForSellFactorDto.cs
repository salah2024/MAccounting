namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllUserRequesterWithUserGroupForSellFactor;



public class ResultGetAllUserRequesterWithUserGroupForSellFactorDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public bool IsUser { get; set; }
    public List<Guid> lstGroups { get; set; }
}