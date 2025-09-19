using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Product.Queries.GetProductForDetails;

public class GetProductForDetailsService: IGetProductForDetailsService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetProductForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetProductForDetailsDto> GetProductForDetails(RequestGetProductForDetailsDto request)
    {
        try
        {
            ResultGetProductForDetailsDto resultGetProductForDetails = _context.Products.Include(Pro => Pro.Category).Where(Pro => Pro.ID == request.ProductId)
                .Select(Pro => new ResultGetProductForDetailsDto
                {
                    CategoryName = Pro.Category.Name,
                    ProductCode = Pro.Code,
                    ProductDescription = Pro.Description,
                    ProductName = Pro.Name,
                    ProductNickName = Pro.NickName,
                    lstProductModel = _context.ProductModels.Include(x => x.ProductModelBarcodes)
                        .Include(x => x.ProductModelUnits).ThenInclude(xx => xx.ProductModelUnitSizes).Include(x => x.ProductModelUnits)
                        .ThenInclude(x => x.BaseInfo).Include(x => x.ProductModelOffCommissions).ThenInclude(x => x.BaseInfoType)
                        .Include(x => x.ProductModelOffCommissions).ThenInclude(x => x.BaseInfoValueType)
                        .Where(p => p.ProductId == Pro.ID)
                        .Select(x => new ResultGetProductModelForProductDetailsDto()
                        {
                            ProductModelName = x.Name,
                            ProductModelMainBarcode = x.MainBarcode,
                            ProductModelDescription = x.Description,
                            lstProductModelBarCode = x.ProductModelBarcodes.Select(BarCode => new ResultGetProductModelBarCodeForProductDetailsDto
                            {
                                BarCode = BarCode.Barcode,
                                Name = BarCode.BarcodeName,
                                Description = BarCode.Description
                            }).ToList(),
                            lstProductModelUnit = x.ProductModelUnits.Select(Unit => new ResultGetProductModelUnitForProductDetailsDto
                            {
                                Count = Unit.Count,
                                CountRelativeToLevelName = x.ProductModelUnits.Where(xx => xx.Level == Unit.LevelNumRelativeToLevel).FirstOrDefault().BaseInfo.Name,
                                CountRelativeToLevel = Unit.LevelNumRelativeToLevel,
                                Level = Unit.Level,
                                UnitName = Unit.BaseInfo.Name,
                                ProductModelUnitSize = Unit.ProductModelUnitSizes.Select(UnitSize => new ResultGetProductModelUnitSizeForProductDetailsDto
                                {
                                    Height = UnitSize.Height,
                                    Length = UnitSize.length,
                                    Volume = UnitSize.Volume,
                                    Weight = UnitSize.Weight,
                                    Width = UnitSize.Width,
                                }).FirstOrDefault(),
                            }).ToList(),
                            lstProductModelOffCommission = x.ProductModelOffCommissions.Select(OffCommissions => new ResultGetProductModelOffCommissionForProductDetailsDto
                            {
                                TypeName = OffCommissions.BaseInfoType.Name,
                                Value = OffCommissions.Value,
                                ValueTypeName = OffCommissions.BaseInfoValueType.Name,
                            }).ToList(),
                            //ProductModelSize = x.ProductModelSizes.Select(Size => new ResultGetProductModelSizeForProductDetailsDto
                            //{
                            //    Height = Size.Height,
                            //    Length = Size.length,
                            //    Volume = Size.Volume,
                            //    Weight = Size.Weight,
                            //    Width = Size.Width,
                            //}).FirstOrDefault()
                        }).ToList(),
                }).FirstOrDefault();
            return new ResultDto<ResultGetProductForDetailsDto>()
            {
                IsSuccess = true,
                Message = "The record found",
                Data = resultGetProductForDetails
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting record info";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<ResultGetProductForDetailsDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null
            };
        }
    }
}