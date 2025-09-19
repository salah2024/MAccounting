using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSHRForStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSFForStoreHouseReceiptReturn;

public class GetAllPMInsertedInSHRForStoreHouseReceiptReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    : IGetAllPMInsertedInSHRForStoreHouseReceiptReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public async Task<ResultDto<List<ProductModelInsertedInStoreHouseReceiptForSHRRDto>>> GetAllPMInsertedInSFForStoreHouseReceiptReturn(GetAllPMInsertedInSHRForStoreHouseReceiptReturnFrm request)
    {
        var qryResult = _context.ProductModelStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId).Select(x => new ProductModelInsertedInStoreHouseReceiptForSHRRDto
        {
            Id = x.ID,
            CategoryId = x.ProductModel.Product.CategoryId,
            CategoryName = x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                               x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                               x.ProductModel.Product.Category.Name,
            ProductModelId = x.ProductModelId,
            ProductModelShowName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                x.ProductModel.Product.Name + " - " +
                (x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModel.Name : ""),
            ProductDate = x.ProductionDate,
            ExpireDate = x.ExpireDate,
            //StorehouseName = x.Storehouse.Name,
            Count = x.AllCount,
            HasTaxAndToll = x.HasTaxAndToll,
            //SellPrice = x.SellPrice,
            Off = x.Off,
            OffTypeName = x.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.OffType.Name,
            //VisitorPoorsant = x.VisitorPoorsant,
            //VisitorPoorsantTypeName = x.VisitorPoorsantType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            //    x.VisitorPoorsantType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.VisitorPoorsantType.Name,
            //lstPropertySubPropertyIds =
            //    x.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllPMInsertedInSFPSIdsForSFDto
            //    {
            //        PropertyId = xx.PropertySubProperty.PropertyId,
            //        PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            //            xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
            //            xx.PropertySubProperty.Property.Name,
            //        SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            //            xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
            //            xx.PropertySubProperty.SubProperty.Name,
            //        InsertDateTime = xx.PropertySubProperty.InsertDateTime
            //    }).OrderBy(x => x.InsertDateTime).ToList(),
        });

        List<ProductModelInsertedInStoreHouseReceiptForSHRRDto> lstPM = await qryResult.ToListAsync();

        return new ResultDto<List<ProductModelInsertedInStoreHouseReceiptForSHRRDto>>
        {
            Data = lstPM,
            IsSuccess = true,
            ListCount = lstPM.Count,
            Message = ConstantKeys.ListMessageCorrectly
        };
    }
}