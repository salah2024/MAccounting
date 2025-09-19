namespace Accounting.Application.Services.DistributeSection.Circular.Queries.GetAllCircular;

public class ResultGetAllCircularDto
{
    public Guid Id { get; set; }
    public Guid? SupplierCircularId { get; set; }
    public string SupplierCircularName { get; set; }

    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; }

    public Guid? ProductModelId { get; set; }
    public string ProductModelName { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public Guid ReceiverId { get; set; }
    public string ReceiverName { get; set; }

}
