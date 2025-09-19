namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierForInsertSC;

public class ResultGetAllSupplierForInsertSCDto
{
    public Guid Id { get; set; }
    public Guid UserInfoId { get; set; }
    public Guid? BrandId { get; set; }
    public string Name { get; set; }
    public string BrandName { get; set; }

}