using Accounting.Application.Interface.ProductSection.ProductModelUnit.Queries.GetUnitsByProductModelId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelUnit;


public interface IProductModelUnitFacade
{
    IGetUnitsByProductModelIdService GetUnitsByProductModelIdService { get; }
}