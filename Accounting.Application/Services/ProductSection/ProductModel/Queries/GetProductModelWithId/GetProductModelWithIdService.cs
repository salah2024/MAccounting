using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetProductModelWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetProductModelWithId;

public class GetProductModelWithIdService(IDataBaseContext context) : IGetProductModelWithIdService
{
    private IDataBaseContext _context = context;

    private string FindRelativeToLevelName(int? LevelNumRelativeToLevel, Guid ProductModelId)
    {
        List<clsProductModelUnit> lstPMU =
            _context.ProductModelUnits.Include(x => x.BaseInfo).Where(x => x.ProductModelId == ProductModelId && x.IsActive == true).ToList();
        string strRTLName = "";
        foreach (var item in lstPMU)
        {
            if (LevelNumRelativeToLevel == item.Level)
            {
                strRTLName = item.BaseInfo.Name;
                break;
            }
        }
        return strRTLName;
    }

    public ResultDto<ResultGetProductModelWithIdDto> GetProductModelWithId(RequestGetProductModelWithIdDto request)
    {
        ResultGetProductModelWithIdDto? ResultProductModel = _context.ProductModels.Include(x => x.ProductModelBarcodes)
            .Include(x => x.ProductModelUnits).ThenInclude(x => x.BaseInfo)
            .Include(x => x.ProductModelUnits).ThenInclude(x => x.ProductModelUnitSizes)
            .Include(x => x.ProductModelOffCommissions).Where(p => p.ID == request.ProductModelId)
            .AsEnumerable()
            .Select(x => new ResultGetProductModelWithIdDto()
            {
                Name = x.Name,
                MainBarcode = x.MainBarcode,
                Description = x.Description,
                KeyWord = x.KeyWord,
                JpProductId = x.JpProductId,
                ProfitRate = x.ProfitRate,
                ProfitRateTypeId = x.ProfitRateTypeId,
                //lstProductModelBarCode = x.ProductModelBarcodes.Select(BarCode => new ResultGetProductModelBarCodeWithIdDto
                //{
                //    BarCode = BarCode.Barcode,
                //    Name = BarCode.BarcodeName,
                //    Description=BarCode.Description
                //}).ToList(),
                lstProductModelUnit = x.ProductModelUnits.Where(x => x.IsActive == true)
                    .Select(Unit => new ResultGetProductModelUnitWithIdDto
                    {
                        Count = Unit.Count,
                        LevelNumRelativeToLevel = Unit.LevelNumRelativeToLevel,
                        Level = Unit.Level,
                        UnitId = Unit.UnitId,
                        UnitName = Unit.BaseInfo.Name,
                        IsDefault = Unit.IsDefault,
                        ProductModelUnitSize = Unit.ProductModelUnitSizes.Where(x => x.IsActive == true).Select(UnitSize => new ResultGetProductModelUnitSizeWithIdDto
                        {
                            Height = UnitSize.Height,
                            Length = UnitSize.length,
                            Volume = UnitSize.Volume,
                            Weight = UnitSize.Weight,
                            Width = UnitSize.Width,
                        }).FirstOrDefault(),
                    }).AsEnumerable().Select(xUnit => new ResultGetProductModelUnitWithIdDto()
                    {
                        Count = xUnit.Count,
                        LevelNumRelativeToLevel = xUnit.LevelNumRelativeToLevel,
                        Level = xUnit.Level,
                        UnitId = xUnit.UnitId,
                        UnitName = xUnit.UnitName,
                        IsDefault = xUnit.IsDefault,
                        RelativeToLevelName = FindRelativeToLevelName(xUnit.LevelNumRelativeToLevel, request.ProductModelId),
                        ProductModelUnitSize = xUnit.ProductModelUnitSize
                    }).OrderBy(x => x.Level).ToList(),
                lstProductModelOffCommission = x.ProductModelOffCommissions.Where(x => x.IsActive == true).Select(OffCommissions => new ResultGetProductModelOffCommissionWithIdDto
                {
                    TypeId = OffCommissions.TypeId,
                    Value = OffCommissions.Value,
                    ValueTypeId = OffCommissions.ValueTypeId,
                }).ToList(),
                ProductModelSize = x.ProductModelUnits.Where(x => x.Level == 0 && x.IsActive == true).Select(Size => new ResultGetProductModelSizeWithIdDto
                {
                    Height = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault() == null
                        ? 0 : Size.ProductModelUnitSizes.Where(x => x.IsActive == true).First().Height,
                    Length = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault() == null
                        ? 0 : Size.ProductModelUnitSizes.Where(x => x.IsActive == true).First().length,
                    Volume = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault() == null
                        ? 0 : Size.ProductModelUnitSizes.Where(x => x.IsActive == true).First().Volume,
                    Weight = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault() == null
                        ? 0 : Size.ProductModelUnitSizes.Where(x => x.IsActive == true).First().Weight,
                    Width = Size.ProductModelUnitSizes.Where(x => x.IsActive == true).FirstOrDefault() == null
                        ? 0 : Size.ProductModelUnitSizes.Where(x => x.IsActive == true).First().Width,
                }).FirstOrDefault()
            }).FirstOrDefault();
        return new ResultDto<ResultGetProductModelWithIdDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.RecordFound,//"The record found",
            Data = ResultProductModel
        };

    }
}