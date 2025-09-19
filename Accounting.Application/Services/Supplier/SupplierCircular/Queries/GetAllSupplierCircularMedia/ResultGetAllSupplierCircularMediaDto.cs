namespace Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;

public class ResultGetAllSupplierCircularMediaDto
{
    public Guid SupplierCircularMediaId { get; set; }
    public Guid SupplierCircularId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }

}
