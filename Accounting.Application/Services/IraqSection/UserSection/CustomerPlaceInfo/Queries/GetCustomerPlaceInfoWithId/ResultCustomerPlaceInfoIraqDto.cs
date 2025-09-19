namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerPlaceInfoWithId;

public class ResultCustomerPlaceInfoIraqDto
{
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public string Phone { get; set; }
    public string PostalCode { get; set; }
    public Guid? RouteId { get; set; }
    public Guid? AreaId { get; set; }
    public Guid? CityId { get; set; }
    public Guid? ProvinceId { get; set; }
    public Guid? CountryId { get; set; }
    public List<CustomerPlaceInfoGuildsIraqDto> GuildIdNames { get; set; }
    public string Address { get; set; }
    public bool IsCompany { get; set; }
    public decimal Metrazh { get; set; }
    public bool HasLicense { get; set; }
    public Guid OwnershipTypeId { get; set; }
    public ResultCustomerPlaceInfoCompanyInfoIraqDto CompanyInfo { get; set; }
}

public class CustomerPlaceInfoGuildsIraqDto
{
    public Guid GuildId { get; set; }
    public string GuildName { get; set; }
}
