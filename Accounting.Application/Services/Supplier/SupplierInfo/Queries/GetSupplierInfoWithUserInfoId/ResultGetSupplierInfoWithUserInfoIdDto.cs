namespace Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;

public class ResultGetSupplierInfoWithUserInfoIdDto
{
    public Guid ID { get; set; }
    public Guid? BrandId { get; set; }
    public bool IsLegal { get; set; }
    public string? RegisterCode { get; set; }
    public string? NationalCode { get; set; }
    public string? EconomicCode { get; set; }
    public List<OtherCallNumbersForGetSupplierInfo> lstUserInfoOtherCallNumbers { get; set; }
}
