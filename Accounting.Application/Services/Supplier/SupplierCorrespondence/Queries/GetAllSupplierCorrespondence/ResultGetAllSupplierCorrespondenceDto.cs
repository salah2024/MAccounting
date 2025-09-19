namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;

public class ResultGetAllSupplierCorrespondenceDto
{
    public Guid Id { get; set; }
    public string SupplierName { get; set; }
    public Guid? UserFromOtherCallNumberId { get; set; }
    public string? UserFromOtherCallNumberName { get; set; }
    public string? UserFullName { get; set; }
    public string? Dialog { get; set; }
}