namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;

public class RequestUpSertOtherCallNumberDto
{
    public Guid CustomerPlaceInfoId { get; set; }
    public Guid OtherCallNumberId { get; set; }
    public Guid PostId { get; set; }
    public string FullName { get; set; }
    public string MobileNumber { get; set; }
    public bool IsDeleted { get; set; }
   
}