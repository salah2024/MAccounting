namespace Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;

public class ResultGetStorehouseWithIdDto
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid? RouteId { get; set; }
    public Guid? AreaId { get; set; }
    public Guid? CityId { get; set; }
    public Guid? ProvinceId { get; set; }
    public Guid? CountryId { get; set; }
    public string Tel { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public string Address { get; set; }
    public string PostalCode { get; set; }
}