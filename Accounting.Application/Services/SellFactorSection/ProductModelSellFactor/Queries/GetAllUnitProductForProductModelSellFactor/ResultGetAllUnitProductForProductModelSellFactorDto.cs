namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllUnitProductForProductModelSellFactor;



public class ResultGetAllUnitProductForProductModelSellFactorDto
{
    public Guid UnitId { get; set; }
    public long Count{ get; set; }
    public int Level{ get; set; }
    public string UnitBaseName { get; set; }
    public string UnitName { get; set; }
        
}