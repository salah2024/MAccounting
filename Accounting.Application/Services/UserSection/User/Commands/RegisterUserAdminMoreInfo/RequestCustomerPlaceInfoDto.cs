namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;

public class RequestCustomerPlaceInfoDto
{
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public string Phone { get; set; }
    public Guid RouteId { get; set; }
    public string Address { get; set; }
    public string RegisterCode { get; set; }
    public string NationalCode { get; set; }
    public string EconomicCode { get; set; }
}