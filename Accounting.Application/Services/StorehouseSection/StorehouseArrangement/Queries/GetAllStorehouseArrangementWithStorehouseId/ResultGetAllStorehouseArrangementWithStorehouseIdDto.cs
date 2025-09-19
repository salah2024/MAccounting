namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetAllStorehouseArrangementWithStorehouseId;



public class ResultGetAllStorehouseArrangementWithStorehouseIdDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}