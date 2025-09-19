namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductUnitForProductModel;

public partial class GetAllProductUnitForProductModelService
{
    public class ResultGetAllProductUnitForProductModelDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
    }
}