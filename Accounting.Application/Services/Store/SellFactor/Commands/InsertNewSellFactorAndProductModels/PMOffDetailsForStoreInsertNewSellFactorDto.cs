namespace Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;

public class PMOffDetailsForStoreInsertNewSellFactorDto
{
    public decimal Value { get; set; }
    public decimal OffValue { get; set; }
    public Guid? OffTypeId { get; set; }
}