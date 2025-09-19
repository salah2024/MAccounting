namespace Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;

public class ProductModelOffForStoreInsertNewSellFactorDto
{
    public List<PMOffDetailsForStoreInsertNewSellFactorDto> lstOffs { get; set; }
    //public List<ProductModelGiftForGetProductModelWithAdditionalCodeDto> lstGifts { get; set; }
    public string UnitName { get; set; }
}