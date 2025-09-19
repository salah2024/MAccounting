namespace Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;

public class ResultGetSupplierCircularWithIdDto
{
    public Guid Id { get; set; }
    public Guid SupplierInfoId { get; set; }
    public string? Topic { get; set; }
    public string? Description { get; set; }

}