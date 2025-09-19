namespace Accounting.Application.Services.ProductSection.Product.Queries.GetAllProduct;

public class ResultGetAllProductDto
{


    public Guid ProductId { get; set; }
    public string CategoryName { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string AdditionalCode { get; set; }
    public string NickName { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public Guid ProductMediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public string BrandName { get; set; }
    public bool BrandIsDisplay { get; set; }
    public DateTime InsertDateTime { get; set; }
    public List<ProductModelForProductListDto> lstProductModelForProductList { get; set; }
    public List<ProductGuildForProductListDto> LstGuildForProductList { get; set; }
}
public class ProductGuildForProductListDto
{
    public string GuildName { get; set; }


}
public class ProductModelForProductListDto
{
    public long StockCount { get; set; }
    public string ProductModelName { get; set; }
    public string KeyWord { get; set; }
    public List<PropertySubPropertyForProductModelInProductListDto> lstPropertySubProperties { get; set; }
}

public class PropertySubPropertyForProductModelInProductListDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
    //public string lstSubPropertyName { get; set; }
}