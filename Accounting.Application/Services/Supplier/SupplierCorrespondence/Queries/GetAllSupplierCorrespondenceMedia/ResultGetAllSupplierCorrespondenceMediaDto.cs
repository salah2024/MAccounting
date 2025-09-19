namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;

public class ResultGetAllSupplierCorrespondenceMediaDto
{
    public Guid SupplierCorrespondenceMediaId { get; set; }
    public Guid SupplierCorrespondenceId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }

}
