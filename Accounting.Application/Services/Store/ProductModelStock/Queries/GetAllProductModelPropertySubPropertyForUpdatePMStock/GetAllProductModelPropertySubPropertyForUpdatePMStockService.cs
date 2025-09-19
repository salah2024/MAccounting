using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetAllProductModelPropertySubPropertyForUpdatePMStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelPropertySubPropertyForUpdatePMStock;



public class GetAllProductModelPropertySubPropertyForUpdatePMStockService : IGetAllProductModelPropertySubPropertyForUpdatePMStockService
{
    private readonly IDataBaseContext _context;
    public GetAllProductModelPropertySubPropertyForUpdatePMStockService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultPSForUpdateProductModelStockDto>>
        GetAllProductModelPropertySubPropertyForUpdatePMStock(RequestPSForUpdateProductModelStockDto Request,string LangId)
    {
        Guid LanguageId = Guid.Parse(LangId); 
        List<ResultPSForUpdateProductModelStockDto> lstProductModelPropertySubProperty =
            _context.ProductModelPropertySubProperties
                .Where(x => x.ProductModelId == Request.ProductModelId)
                .Select(PMPS=>new ResultPSForUpdateProductModelStockDto
                {
                    PropertySubPropertyId= PMPS.PropertySubPropertyId,
                    PropertyName= PMPS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        PMPS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        PMPS.PropertySubProperty.Property.Name,
                    SubPropertyName= PMPS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        PMPS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        PMPS.PropertySubProperty.SubProperty.Name,
                }).AsQueryable().ToList();

        return new ResultDto<List<ResultPSForUpdateProductModelStockDto>>
        {
            Data = lstProductModelPropertySubProperty,
            IsSuccess = true,
            ListCount = lstProductModelPropertySubProperty.Count,
            Message = "The list was returned correctly"
        };
    }
}