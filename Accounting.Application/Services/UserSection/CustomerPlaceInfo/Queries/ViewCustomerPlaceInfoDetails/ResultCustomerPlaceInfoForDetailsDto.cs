namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.ViewCustomerPlaceInfoDetails;

public class ResultCustomerPlaceInfoForDetailsDto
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
    public ResultCustomerPlaceInfoCompanyInfoForDetailsDto CompanyInfo { get; set; }

}