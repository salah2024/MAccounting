namespace Accounting.Application.Services.Store.Order.Queries.StoreGetUserOrder;

public class ResultGetUserOrderDetailsDto
{
    public Guid Id { get; set; }
    public DateTime InsertDate { get; set; }
    public string UserRequester { get; set; }
    public string Code { get; set; }
    public bool? Confirm { get; set; }
    public string AllFactorPrice { get; set; }
    public List<ProductModelForGetUserOrderDetailsDto> lstPM { get; set; }
}