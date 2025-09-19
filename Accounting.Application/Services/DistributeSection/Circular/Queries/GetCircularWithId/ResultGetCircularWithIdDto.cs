namespace Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularWithId;

public class ResultGetCircularWithIdDto
{
    public Guid Id { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ProductModelId { get; set; }
    public Guid? ReceiverId { get; set; }
    public Guid? SupplierCircularId { get; set; }
}
