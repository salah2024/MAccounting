namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModel;

public class ResultGetAllProductModelDto
{
    public Guid ProductModelId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string MainBarCode { get; set; }
    public string BaseUnitName { get; set; }
    public string KeyWord { get; set; }
    public Guid? ProductModelMediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public DateTime InsertDateTime { get; set; }
    public List<Guid> lstStorehouseIds { get; set; }
    public List<string> lstStorehouseNames { get; set; }
    public List<ResultGetOffCommissionForAllProductModel> lstOffCommisstion { get; set; }
    public List<ProductModelUnitsForGetAllProductModelDto> lstProductModelUnits { get; set; }
    public List<MoreBarCodeForGetAllProductModelDto> lstMoreBarCodeForGetAllProductModels { get; set; }
    public List<PropertySubPropertiesForGetAllProductModelDto> lstPropertySubPropertiesForGetAllProductModels { get; set; }
    public List<PSPForGetAllProductModelDto> ProductModelPropertySubProperties { get; set; }
    //public ResultGetSizeForAllProductModel? ProductModelSize { get; set; }
}

public class MoreBarCodeForGetAllProductModelDto
{
    public string Name { get; set; }
    public string BarCode { get; set; }
}

public class PropertySubPropertiesForGetAllProductModelDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubAttributes { get; set; }
}