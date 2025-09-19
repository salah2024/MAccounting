using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelStoreHouseReceiptWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelStoreHouseReceiptWithId;

public class GetProductModelStoreHouseReceiptWithIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetProductModelStoreHouseReceiptWithIdService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private List<PropertySubPropertyWithIdDto> GetPropertySubProperty(List<ProductModelStoreHouseReceiptPropertySubPropertySeparateDto> PMSHRPS)
    {
        List<PropertySubPropertyWithIdDto> lstPropertySubPropertyForPMSHR = new List<PropertySubPropertyWithIdDto>();
        foreach (var item in PMSHRPS)
        {
            bool blnCheckPropertyIdIsExistInList = false;
            foreach (var item1 in lstPropertySubPropertyForPMSHR)
            {
                if (item.PropertyId == item1.PropertyId)
                {
                    blnCheckPropertyIdIsExistInList = true;
                    break;
                }
            }
            if (!blnCheckPropertyIdIsExistInList)
            {
                List<SubPropertiesDto> mylstSubProperties = new List<SubPropertiesDto>();
                foreach (var item2 in PMSHRPS)
                {
                    if (item.PropertyId == item2.PropertyId)
                    {
                        SubPropertiesDto subProperty = new SubPropertiesDto
                        {
                            SubProperty = item2.SubPropertyId
                        };
                        mylstSubProperties.Add(subProperty);
                    }
                }
                PropertySubPropertyWithIdDto PropertySubPropertyForPMSHRDto = new PropertySubPropertyWithIdDto
                {
                    PropertyId = item.PropertyId,
                    lstSubProperties = mylstSubProperties
                };
                lstPropertySubPropertyForPMSHR.Add(PropertySubPropertyForPMSHRDto);
            }
        }
        return lstPropertySubPropertyForPMSHR;
    }
    public ResultDto<ResultProductModelStoreHouseReceiptWithIdDto> GetProductModelStoreHouseReceiptWithId(RequestProductModelStoreHouseReceiptWithIdDto Request)
    {
        var ProductModelStoreHouseReceipts = _context.ProductModelStoreHouseReceipts.Where(x => x.ID == Request.ProductModelStoreHouseReceiptId)
            .Select(x => new ResultProductModelStoreHouseReceiptWithIdDto()
            {
                CategoryId = x.ProductModel.Product.CategoryId,
                ProductId = x.ProductModel.ProductId,
                ProductModelId = x.ProductModelId,
                ProductionDate = x.ProductionDate,
                ExpireDate = x.ExpireDate,
                HasTaxAndToll = x.HasTaxAndToll,
                TaxValue = x.TaxValue,
                TaxValueInBaseCurrency = x.TaxValueInBaseCurrency,
                TollValue = x.TollValue,
                TollValueInBaseCurrency = x.TollValueInBaseCurrency,
                TaxAndTollValueType = x.TaxAndTollTypeId,
                Off = x.Off,
                OffInBaseCurrency = x.OffInBaseCurrency,
                OffTypeId = x.OffTypeId,
                BuyPrice = x.BuyPrice,
                BuyPriceInBaseCurrency = x.BuyPriceInBaseCurrency,
                CarryPrice = x.CarryPrice,
                CarryPriceInBaseCurrency = x.CarryPriceInBaseCurrency,
                BN = x.BN,
                StorehouseId = x.StorehouseId,
                MainSellPrice = x.MainSellPrice,
                MainSellPriceInBaseCurrency = x.MainSellPriceInBaseCurrency,
                AllCount = x.AllCount,
                productModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   x.ProductModel.Name,
                productName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   x.ProductModel.Product.Name,
                lstValues = x.ProductModelStoreHouseReceiptValueses.Select(item => new ValuesForPMSHRWithId
                {
                    ProductUnitId = item.ProductUnitId,
                    Count = item.Count,
                }).ToList(),
                lstPropertySubProperties = x.ProductModelStoreHouseReceiptPropertySubProperties.Select(item => new PropertySubPropertyForPMSHRWithIdDto
                {
                    PropertyId = item.PropertySubProperty.PropertyId,
                    SubPropertyId = item.PropertySubProperty.SubPropertyId
                }).ToList()
            }).AsQueryable();

        if (ProductModelStoreHouseReceipts.Count() != 0)
        {
            string strMessage = ConstantKeys.RecordFound; //"The record found";
            ResultProductModelStoreHouseReceiptWithIdDto? ResultProductModelStoreHouseReceipts = ProductModelStoreHouseReceipts.FirstOrDefault();
            return new ResultDto<ResultProductModelStoreHouseReceiptWithIdDto>()
            {
                Data = ResultProductModelStoreHouseReceipts,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;// "The record was not found";
            return new ResultDto<ResultProductModelStoreHouseReceiptWithIdDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}