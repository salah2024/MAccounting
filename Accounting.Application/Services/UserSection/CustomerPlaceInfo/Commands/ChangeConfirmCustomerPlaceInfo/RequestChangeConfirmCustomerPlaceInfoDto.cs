namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;

public class RequestChangeConfirmCustomerPlaceInfoDto
{
    public Guid CustomerPlaceInfoId { get; set; }
    public bool IsConfirm { get; set; }
}