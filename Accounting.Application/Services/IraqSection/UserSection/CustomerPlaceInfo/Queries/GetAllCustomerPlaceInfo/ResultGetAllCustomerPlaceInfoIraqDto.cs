namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfo;

public class ResultGetAllCustomerPlaceInfoIraqDto
{
    public Guid CustomerPlaceInfoId { get; set; }
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public string Phone { get; set; }
    public string PostalCode { get; set; }
    public string RouteName { get; set; }
    public string AreaName { get; set; }
    public string CityName { get; set; }
    public string ProvinceName { get; set; }
    public string CountryName { get; set; }
    public string Address { get; set; }
    public List<string> lstGuildNames { get; set; }
    public bool IsCompany { get; set; }
    public decimal Metrazh { get; set; }
    public bool HasLicense { get; set; } = true;
    public bool IsConfirm { get; set; } 
    public Guid OwnershipTypeId { get; set; }
    public string OwnershipTypeName { get; set; }
    public string WholeSalerName { get; set; }
    public Guid CustomerPlaceInfoMediaId { get; set; }
    public ResultGetAllCustomerPlaceInfoCompanyInfoIraqDto CompanyInfo { get; set; }
    public List<GetAllClassForCustomerPlaceInfoIraqDto> Classes { get; set; }
}

public class GetAllClassForCustomerPlaceInfoIraqDto
{
    public Guid ClassId { get; set; }
    public string ClassName { get; set; }
}