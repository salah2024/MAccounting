namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;

public class OtherCallNumberDto
{
    public Guid OtherCallNumberId { get; set; }
    public Guid PostId { get; set; }
    public string PostName { get; set; }
    public string FullName { get; set; }
}