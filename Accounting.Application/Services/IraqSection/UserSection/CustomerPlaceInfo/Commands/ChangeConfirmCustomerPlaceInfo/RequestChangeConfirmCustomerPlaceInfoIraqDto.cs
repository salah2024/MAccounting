namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ChangeConfirmCustomerPlaceInfo;

public class RequestChangeConfirmCustomerPlaceInfoIraqDto
{
    public Guid CustomerPlaceInfoId { get; set; }
    public bool IsConfirm { get; set; }
}