namespace Accounting.Application.Services.SellFactorSection.SellFactor.Forms;

public class AddRequesterAndReceiverToSellFactorDto
{
    public Guid UserRequesterId { get; set; }
    public Guid UserReceiverId { get; set; }
}