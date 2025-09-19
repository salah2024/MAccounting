namespace Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;

public class OtherCallNumbersForGetSupplierInfo
{
    public Guid? UserFromOtherCallNumberId { get; set; }
    public Guid? PostInPlaceTypeId { get; set; }
    public Guid? CustomerPlaceInfoId { get; set; }
    public string? Name { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Description { get; set; }
}
