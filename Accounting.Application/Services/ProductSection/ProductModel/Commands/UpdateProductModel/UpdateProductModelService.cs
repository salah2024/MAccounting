using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.UpdateProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModel;

public class UpdateProductModelService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IUpdateProductModelService
{
    private IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public ResultDto UpdateProductModel(UpdateProductModelFrm request)
    {
        clsProductModel? ProductModel = _context.ProductModels.FirstOrDefault(p => p.ID == request.ProductModelId);
        if (ProductModel != null)
        {
            if (ProductModel.MainBarcode == request.MainBarcode)
            {
                return ProductModelChange(request, ProductModel);
            }
            else
            {
                bool checkExistBarCode = _context.ProductModels.Any(a => a.MainBarcode == request.MainBarcode);
                if (checkExistBarCode)
                {
                    string strMessage = "The Item BarCode Entered Is Duplicate";
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = strMessage
                    };
                }
                else
                {
                    return ProductModelChange(request, ProductModel);
                }
            }
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound //"The productmodel was not found"
            };
        }
    }
    public ResultDto ProductModelChange(UpdateProductModelFrm request, clsProductModel ProductModel)
    {
        ProductModel.Name = request.Name;
        ProductModel.ProfitRate = request.ProfitRate;
        ProductModel.ProfitRateTypeId = request.ProfitRateTypeId;
        ProductModel.JpProductId = request.JpProductId;
        ProductModel.Description = request.Description;
        ProductModel.UpdateDateTime = _now;
        ProductModel.UpdaterId = _userId;
        ProductModel.KeyWord = request.KeyWord;

        //List<clsProductModelBarcode> lstCurrentProductModelBarcode =
        //    _context.ProductModelBarcodes.Where(x => x.ProductModelId == request.ProductModelId).ToList();
        //foreach (var item in lstCurrentProductModelBarcode)
        //{
        //    item.IsDeleted = true;
        //    item.RemoveDateTime = DateTime.Now;
        //}
        //foreach (var item in request.lstProductModelBarCode)
        //{
        //    clsProductModelBarcode productModelBarcode = new clsProductModelBarcode()
        //    {
        //        ProductModelId = request.ProductModelId,
        //        Barcode = item.BarCode,
        //        BarcodeName = item.Name,
        //        Description=item.Description,
        //    };
        //    _context.ProductModelBarcodes.Add(productModelBarcode);
        //}

        List<clsProductModelOffCommission> lstCurrentProductModelOffCommission =
            _context.ProductModelOffCommissions.Where(x => x.ProductModelId == request.ProductModelId).ToList();

        foreach (var CurrentProductModelOffCommission in lstCurrentProductModelOffCommission)
        {
            bool IsProductModelOffCommissionChange = false;
            long lngNewValue = 0;
            Guid gTypeId = new Guid();
            Guid gValueTypeId = new Guid();
            foreach (var NewItem in request.lstProductModelOffCommission)
            {
                if (CurrentProductModelOffCommission.TypeId == NewItem.TypeId)
                {
                    if (NewItem.Value != CurrentProductModelOffCommission.Value)
                    {
                        lngNewValue = NewItem.Value;
                        gTypeId = NewItem.TypeId;
                        gValueTypeId = NewItem.ValueTypeId;
                        IsProductModelOffCommissionChange = true;
                        break;
                    }
                }
            }
            if (IsProductModelOffCommissionChange)
            {
                CurrentProductModelOffCommission.UpdateDateTime = _now;
                CurrentProductModelOffCommission.IsActive = false;
                CurrentProductModelOffCommission.ToDate = _now;
                clsProductModelOffCommission productModelOffCommission = new clsProductModelOffCommission()
                {
                    ProductModelId = request.ProductModelId,
                    TypeId = gTypeId,
                    Value = lngNewValue,
                    ValueTypeId = gValueTypeId,
                    FromDate = _now,
                };
                _context.ProductModelOffCommissions.Add(productModelOffCommission);
            }
        }

        if (request.lstProductModelUnit.Count != 0)
        {
            List<clsProductModelUnit> lstCurrentProductModelUnit =
                _context.ProductModelUnits.Where(x => x.ProductModelId == request.ProductModelId).ToList();
            foreach (var CPMU in lstCurrentProductModelUnit)
            {
                CPMU.UpdateDateTime = _now;
                CPMU.UpdaterId = _userId;
                CPMU.ToDate = _now;
                CPMU.IsActive = false;
                clsProductModelUnitSize? currentProductModelUnitSize =
                    _context.ProductModelUnitSizes.FirstOrDefault(x => x.ProductModelUnitId == CPMU.ID);
                if (currentProductModelUnitSize != null)
                {
                    currentProductModelUnitSize.UpdateDateTime = _now;
                    currentProductModelUnitSize.ToDate = _now;
                    currentProductModelUnitSize.IsActive = false;
                }
            }

            int intCountIsDefault = 0;
            bool blnIsDefault = false;

            foreach (var PMU in request.lstProductModelUnit)
            {
                Guid CurrentProductModelUnitId = Guid.NewGuid();

                //هر مدل محصول بایستی فقط یک واحد به عنوان پیش فرض داشته یاشد
                bool blnSetIsDefault = PMU.IsDefault != null ? PMU.IsDefault.Value : false;
                if (blnSetIsDefault)
                    intCountIsDefault++;

                if (intCountIsDefault == 1)
                {
                    blnIsDefault = true;
                }
                else
                    blnIsDefault = false;


                clsProductModelUnit productModelUnitNew = new clsProductModelUnit()
                {
                    ID = CurrentProductModelUnitId,
                    Count = PMU.Count,
                    UnitId = PMU.UnitId,
                    Level = PMU.Level,
                    LevelNumRelativeToLevel = PMU.LevelNumRelativeToLevel,
                    ProductModelId = request.ProductModelId,
                    FromDate = _now,
                    IsDefault = blnIsDefault
                };
                _context.ProductModelUnits.Add(productModelUnitNew);

                clsProductModelUnitSize productModelUnitSize = new clsProductModelUnitSize()
                {
                    ProductModelUnitId = CurrentProductModelUnitId,
                    length = PMU.ProductModelUnitSize.Length == 0 ? 1 : PMU.ProductModelUnitSize.Length,
                    Width = PMU.ProductModelUnitSize.Width == 0 ? 1 : PMU.ProductModelUnitSize.Width,
                    Height = PMU.ProductModelUnitSize.Height == 0 ? 1 : PMU.ProductModelUnitSize.Height,
                    Weight = PMU.ProductModelUnitSize.Weight == 0 ? 1 : PMU.ProductModelUnitSize.Weight,
                    Volume = PMU.ProductModelUnitSize.Volume == 0 ? 1 : PMU.ProductModelUnitSize.Volume,
                    FromDate = _now
                };
                _context.ProductModelUnitSizes.Add(productModelUnitSize);
            }
            //int i = 0;
            //bool blnIsChange = false;
            //foreach (var productModelUnit in request.lstProductModelUnit)
            //{
            //    bool blnCheckFind = false;
            //    foreach (var CurrentProductModelUnit in lstCurrentProductModelUnit)
            //    {
            //        Guid CurrentProductModelUnitId = CurrentProductModelUnit.ID;
            //        if (CurrentProductModelUnit.UnitId == productModelUnit.UnitId)
            //        {
            //            blnCheckFind = true;
            //            if (CurrentProductModelUnit.LevelNumRelativeToLevel != productModelUnit.LevelNumRelativeToLevel
            //                || CurrentProductModelUnit.Count != productModelUnit.Count)
            //            {
            //                CurrentProductModelUnit.UpdateDateTime = DateTime.Now;
            //                CurrentProductModelUnit.ToDate = DateTime.Now;
            //                CurrentProductModelUnit.IsActive = false;

            //                CurrentProductModelUnitId = Guid.NewGuid();
            //                clsProductModelUnit productModelUnitNew = new clsProductModelUnit()
            //                {
            //                    ID = CurrentProductModelUnitId,
            //                    Count = productModelUnit.Count,
            //                    UnitId = productModelUnit.UnitId,
            //                    Level = productModelUnit.Level,
            //                    LevelNumRelativeToLevel = productModelUnit.LevelNumRelativeToLevel,
            //                    ProductModelId = request.ProductModelId,
            //                    FromDate = DateTime.Now,
            //                };
            //                _context.ProductModelUnits.Add(productModelUnitNew);
            //            }

            //            clsProductModelUnitSize currentProductModelUnitSize =
            //                _context.ProductModelUnitSizes.FirstOrDefault(x => x.ProductModelUnitId == CurrentProductModelUnit.ID);
            //            if (currentProductModelUnitSize != null)
            //            {
            //                if (currentProductModelUnitSize.length != productModelUnit.ProductModelUnitSize.Length
            //                 || currentProductModelUnitSize.Width != productModelUnit.ProductModelUnitSize.Width
            //                 || currentProductModelUnitSize.Height != productModelUnit.ProductModelUnitSize.Height
            //                 || currentProductModelUnitSize.Weight != productModelUnit.ProductModelUnitSize.Weight
            //                 || currentProductModelUnitSize.Volume != productModelUnit.ProductModelUnitSize.Volume)
            //                {
            //                    currentProductModelUnitSize.UpdateDateTime = DateTime.Now;
            //                    currentProductModelUnitSize.ToDate = DateTime.Now;
            //                    currentProductModelUnitSize.IsActive = false;

            //                    clsProductModelUnitSize productModelUnitSize = new clsProductModelUnitSize()
            //                    {
            //                        ProductModelUnitId = CurrentProductModelUnitId,
            //                        length = productModelUnit.ProductModelUnitSize.Length == 0 ? 1 : productModelUnit.ProductModelUnitSize.Length,
            //                        Width = productModelUnit.ProductModelUnitSize.Width == 0 ? 1 : productModelUnit.ProductModelUnitSize.Width,
            //                        Height = productModelUnit.ProductModelUnitSize.Height == 0 ? 1 : productModelUnit.ProductModelUnitSize.Height,
            //                        Weight = productModelUnit.ProductModelUnitSize.Weight == 0 ? 1 : productModelUnit.ProductModelUnitSize.Weight,
            //                        Volume = productModelUnit.ProductModelUnitSize.Volume == 0 ? 1 : productModelUnit.ProductModelUnitSize.Volume,
            //                        FromDate = DateTime.Now
            //                    };
            //                    _context.ProductModelUnitSizes.Add(productModelUnitSize);
            //                }
            //            }
            //        }
            //    }
            //    if (!blnCheckFind)
            //    {
            //        Guid CurrentProductModelUnitId = Guid.NewGuid();
            //        clsProductModelUnit productModelUnitNew = new clsProductModelUnit()
            //        {
            //            ID = CurrentProductModelUnitId,
            //            Count = productModelUnit.Count,
            //            UnitId = productModelUnit.UnitId,
            //            Level = productModelUnit.Level,
            //            LevelNumRelativeToLevel = productModelUnit.LevelNumRelativeToLevel,
            //            ProductModelId = request.ProductModelId,
            //            FromDate = DateTime.Now,
            //        };
            //        _context.ProductModelUnits.Add(productModelUnitNew);

            //        clsProductModelUnitSize productModelUnitSize = new clsProductModelUnitSize()
            //        {
            //            ProductModelUnitId = CurrentProductModelUnitId,
            //            length = productModelUnit.ProductModelUnitSize.Length == 0 ? 1 : productModelUnit.ProductModelUnitSize.Length,
            //            Width = productModelUnit.ProductModelUnitSize.Width == 0 ? 1 : productModelUnit.ProductModelUnitSize.Width,
            //            Height = productModelUnit.ProductModelUnitSize.Height == 0 ? 1 : productModelUnit.ProductModelUnitSize.Height,
            //            Weight = productModelUnit.ProductModelUnitSize.Weight == 0 ? 1 : productModelUnit.ProductModelUnitSize.Weight,
            //            Volume = productModelUnit.ProductModelUnitSize.Volume == 0 ? 1 : productModelUnit.ProductModelUnitSize.Volume,
            //            FromDate = DateTime.Now
            //        };
            //        _context.ProductModelUnitSizes.Add(productModelUnitSize);
            //    }
            //}
            //if (blnIsChange)
            //{
            //    foreach (var productModelUnit in request.lstProductModelUnit)
            //    {
            //        Guid productModeUnitlId = Guid.NewGuid();
            //        clsProductModelUnit productModelUnitNew = new clsProductModelUnit()
            //        {
            //            ID = productModeUnitlId,
            //            Count = productModelUnit.Count,
            //            UnitId = productModelUnit.UnitId,
            //            Level = productModelUnit.Level,
            //            LevelNumRelativeToLevel = productModelUnit.LevelNumRelativeToLevel,
            //            ProductModelId = request.ProductModelId,
            //            FromDate = DateTime.Now,
            //        };
            //        _context.ProductModelUnits.Add(productModelUnitNew);

            //        if (productModelUnit.ProductModelUnitSize.Length != 0 || productModelUnit.ProductModelUnitSize.Width != 0 ||
            //            productModelUnit.ProductModelUnitSize.Height != 0 || productModelUnit.ProductModelUnitSize.Weight != 0 ||
            //            productModelUnit.ProductModelUnitSize.Volume != 0)
            //        {
            //            clsProductModelUnitSize productModelUnitSize = new clsProductModelUnitSize()
            //            {
            //                ProductModelUnitId = productModeUnitlId,
            //                length = productModelUnit.ProductModelUnitSize.Length == 0 ? 1 : productModelUnit.ProductModelUnitSize.Length,
            //                Width = productModelUnit.ProductModelUnitSize.Width == 0 ? 1 : productModelUnit.ProductModelUnitSize.Width,
            //                Height = productModelUnit.ProductModelUnitSize.Height == 0 ? 1 : productModelUnit.ProductModelUnitSize.Height,
            //                Weight = productModelUnit.ProductModelUnitSize.Weight == 0 ? 1 : productModelUnit.ProductModelUnitSize.Weight,
            //                Volume = productModelUnit.ProductModelUnitSize.Volume == 0 ? 1 : productModelUnit.ProductModelUnitSize.Volume,
            //                FromDate = DateTime.Now
            //            };
            //            _context.ProductModelUnitSizes.Add(productModelUnitSize);
            //        }
            //    }
            //}
        }

        //clsProductModelSize currentProductModelSize =
        //    _context.ProductModelSizes.FirstOrDefault(x => x.ProductModelId == request.ProductModelId);
        //if (currentProductModelSize != null)
        //{
        //    if (currentProductModelSize.length != request.ProductModelSize.Length
        //     || currentProductModelSize.Width != request.ProductModelSize.Width
        //     || currentProductModelSize.Height != request.ProductModelSize.Height
        //     || currentProductModelSize.Weight != request.ProductModelSize.Weight
        //     || currentProductModelSize.Volume != request.ProductModelSize.Volume)
        //    {
        //        currentProductModelSize.UpdateDateTime = DateTime.Now;
        //        currentProductModelSize.ToDate = DateTime.Now;
        //        currentProductModelSize.IsActive = false;
        //        if (request.ProductModelSize.Length != 0 || request.ProductModelSize.Width != 0 ||
        //        request.ProductModelSize.Height != 0 || request.ProductModelSize.Weight != 0 ||
        //            request.ProductModelSize.Volume != 0)
        //        {
        //            clsProductModelSize productModelSize = new clsProductModelSize()
        //            {
        //                ProductModelId = request.ProductModelId,
        //                length = request.ProductModelSize.Length == 0 ? 1 : request.ProductModelSize.Length,
        //                Width = request.ProductModelSize.Width == 0 ? 1 : request.ProductModelSize.Width,
        //                Height = request.ProductModelSize.Height == 0 ? 1 : request.ProductModelSize.Height,
        //                Weight = request.ProductModelSize.Weight == 0 ? 1 : request.ProductModelSize.Weight,
        //                Volume = request.ProductModelSize.Volume == 0 ? 1 : request.ProductModelSize.Volume,
        //                FromDate = DateTime.Now
        //            };
        //            _context.ProductModelSizes.Add(productModelSize);
        //        }
        //    }
        //}
        _context.SaveChanges();
        return new ResultDto()
        {
            IsSuccess = true,
            Message = ConstantKeys.UpdateDoneSuccessfully //"Update was successful"
        };
    }
}