using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFForSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFForSellFactorReturn;

public class GetAllPMInsertedInSFForSellFactorReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    : IGetAllPMInsertedInSFForSellFactorReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public async Task<ResultDto<List<ProductModelInsertedInSellFactorForSFRDto>>> GetAllPMInsertedInSFForSellFactorReturn(GetAllPMInsertedInSFForSellFactorReturnFrm request)
    {
        var qryResult = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == request.SellFactorId).Select(x => new ProductModelInsertedInSellFactorForSFRDto
        {
            Id = x.ID,
            CategoryId = x.ProductModelStock.ProductModel.Product.CategoryId,
            CategoryName = x.ProductModelStock.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                               x.ProductModelStock.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                               x.ProductModelStock.ProductModel.Product.Category.Name,
            ProductModelStockId = x.ProductModelStockId,
            ProductModelShowName = x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                x.ProductModelStock.ProductModel.Product.Name + " - " +
                (x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStock.ProductModel.Name : ""),
            ProductDate = x.ProductModelStock.ProductDate,
            ExpireDate = x.ProductModelStock.ExpireDate,
            StorehouseName = x.ProductModelStock.Storehouse.Name,
            Count = x.Count,
            HasTaxAndToll = x.HasTaxAndToll,
            SellPrice = x.SellPrice,
            Off = x.Off,
            OffTypeName = x.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.OffType.Name,
            VisitorPoorsant = x.VisitorPoorsant,
            VisitorPoorsantTypeName = x.VisitorPoorsantType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.VisitorPoorsantType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.VisitorPoorsantType.Name,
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

        List<ProductModelInsertedInSellFactorForSFRDto> lstPM = await qryResult.ToListAsync();

        List<clsSellFactorReturn> lstSellFactorReturn = await _context.SellFactorReturns.Include(x => x.sellFactor).Where(x => x.SellFactorId == request.SellFactorId).ToListAsync();
        List<Guid> lstSFR = lstSellFactorReturn.Select(x => x.ID).ToList();
        List<clsProductModelStockSellFactorReturn> lstPMSSFR = await _context.ProductModelStockSellFactorReturns.Where(x => lstSFR.Contains(x.SellFactorReturnId)).ToListAsync();

        foreach (var item in lstPM)
        {
            long lngBeforeReturnCount = 0;
            foreach (var _PMSSFR in lstPMSSFR)
            {
                if (item.Id == _PMSSFR.ProductModelStockSellFactorId)
                {
                    lngBeforeReturnCount += _PMSSFR.ReturnCount;
                    break;
                }
            }
            item.RemainCount = item.Count - lngBeforeReturnCount;
        }

        return new ResultDto<List<ProductModelInsertedInSellFactorForSFRDto>>
        {
            Data = lstPM,
            IsSuccess = true,
            ListCount = lstPM.Count,
            Message = ConstantKeys.ListMessageCorrectly
        };
    }
}