namespace Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;

public class ResultGetAllSupplierForSCDto
{
    public Guid Id { get; set; }
    public Guid UserInfoId { get; set; }
    public Guid? BrandId { get; set; }
    public string Name { get; set; }
    public string BrandName { get; set; }

}
