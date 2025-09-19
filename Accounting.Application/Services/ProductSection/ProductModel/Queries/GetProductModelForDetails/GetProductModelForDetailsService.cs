using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelForDetails;

public class GetProductModelForDetailsService: IGetProductModelForDetailsService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetProductModelForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetProductModelForDetailsDto> GetProductModelForDetails(RequestGetProductModelForDetailsDto request)
    {
        try
        {
            ResultGetProductModelForDetailsDto ResultProductModel = _context.ProductModels.Include(x => x.ProductModelBarcodes)
                .Include(x => x.ProductModelUnits).ThenInclude(x => x.ProductModelUnitSizes)
                .Include(x => x.ProductModelUnits).ThenInclude(x => x.BaseInfo)
                .Include(x => x.ProductModelOffCommissions).ThenInclude(x => x.BaseInfoValueType)
                .Include(x => x.ProductModelOffCommissions).ThenInclude(x => x.BaseInfoType)
                .Where(p => p.ID == request.ProductModelId)
                .Select(x => new ResultGetProductModelForDetailsDto()
                {
                    Name = x.Name,
                    MainBarcode = x.MainBarcode,
                    Description = x.Description,
                    lstProductModelBarCode = x.ProductModelBarcodes.Select(BarCode => new ResultGetProductModelBarCodeForDetailsDto
                    {
                        BarCode = BarCode.Barcode,
                        Name = BarCode.BarcodeName,
                    }).ToList(),
                    lstProductModelUnit = x.ProductModelUnits.Where(x=>x.IsActive==true).Select(Unit => new ResultGetProductModelUnitForDetailsDto
                    {
                        Count = Unit.Count,
                        CountRelativeToLevelName = x.ProductModelUnits.Where(x => x.IsActive == true).Where(xx=>xx.Level==Unit.LevelNumRelativeToLevel).FirstOrDefault().BaseInfo.Name,
                        CountRelativeToLevel = Unit.LevelNumRelativeToLevel,
                        Level = Unit.Level,
                        UnitName = Unit.BaseInfo.Name,
                        ProductModelUnitSize = Unit.ProductModelUnitSizes.Where(x => x.IsActive == true).Select(UnitSize => new ResultGetProductModelUnitSizeForDetailsDto
                        {
                            Height = UnitSize.Height,
                            Length = UnitSize.length,
                            Volume = UnitSize.Volume,
                            Weight = UnitSize.Weight,
                            Width = UnitSize.Width,
                        }).FirstOrDefault(),
                    }).ToList(),
                    lstProductModelOffCommission = x.ProductModelOffCommissions.Where(x => x.IsActive == true).Select(OffCommissions => new ResultGetProductModelOffCommissionForDetailsDto
                    {
                        TypeName = OffCommissions.BaseInfoType.Name,
                        Value = OffCommissions.Value,
                        ValueTypeName = OffCommissions.BaseInfoValueType.Name,
                    }).ToList(),
                    ProductModelSize = x.ProductModelUnits.Where(x => x.Level == 0 && x.IsActive==true).Select(Size => new ResultGetProductModelSizeForDetailsDto
                    {
                        Height = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault().Height,
                        Length = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault().length,
                        Volume = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault().Volume,
                        Weight = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault().Weight,
                        Width = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault().Width,
                    }).FirstOrDefault()
                }).FirstOrDefault();
            return new ResultDto<ResultGetProductModelForDetailsDto>()
            {
                IsSuccess = true,
                Message = "The record found",
                Data = ResultProductModel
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
            return new ResultDto<ResultGetProductModelForDetailsDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetProductModelForDetailsDto()
            };
        }
    }
}