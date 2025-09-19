namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.ViewCustomerPlaceInfoDetails;

public class ResultCustomerPlaceInfoForDetailsIraqDto
{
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
    public List<string> lstGuildNames { get; set; }
    public string Address { get; set; }
    public ResultCustomerPlaceInfoCompanyInfoForDetailsIraqDto CompanyInfo { get; set; }

}