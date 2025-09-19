namespace Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;

public class ResultGetCustomerPlaceRacoWithCustomerPlaceIdDto
{
    public Guid CustomerPlaceInfoId { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Lat { get; set; }
    public decimal Lng { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public decimal Metrazh { get; set; }
    public Guid GuildId { get; set; }
    public Guid ClassId { get; set; }
    public bool IsConfirm { get; set; }
}