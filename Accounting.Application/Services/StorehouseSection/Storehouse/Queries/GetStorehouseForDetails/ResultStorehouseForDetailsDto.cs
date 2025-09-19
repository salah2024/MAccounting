namespace Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;

public class ResultStorehouseForDetailsDto
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Address { get; set; }
    public string Tel { get; set; }
    public string PostalCode { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
}