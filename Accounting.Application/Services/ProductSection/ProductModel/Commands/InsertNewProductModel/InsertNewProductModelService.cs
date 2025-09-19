using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.InsertNewProductModel;
using Accounting.Application.Services.ProductSection.ProductModel.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.InsertNewProductModel;

public class InsertNewProductModelService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertNewProductModelService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    private string GetAdditionalCodeForProductModelInsert(Guid ProductId)
    {
        clsProduct? currentProduct = _context.Products.Where(c => c.ID == ProductId).FirstOrDefault();
        string getProductAdditionalCode = "";
        if (currentProduct != null)
        {
            getProductAdditionalCode = currentProduct.AdditionalCode;
        }

        var getLastAdditionalCode1 = _context.ProductModels.Where(c => c.ProductId == ProductId && (!c.Name.ToLower().Contains("withoutmodel")))
            .Select(item => new ProductModelAddtionalCodDto
            {
                AdditionalCode = item.AdditionalCode,
                dAdditionalCode = decimal.Parse(item.AdditionalCode),
            }).ToList();

        var getLastAdditionalCodeNew = getLastAdditionalCode1.OrderByDescending(cc => cc.dAdditionalCode).FirstOrDefault();
        if (getLastAdditionalCodeNew == null)
        {
            return getProductAdditionalCode + "01";
        }
        else
        {
            return (getLastAdditionalCodeNew.dAdditionalCode + 1).ToString("000000000");
            //return getProductAdditionalCode + strNewAdditionalCode;
        }
    }
    public ResultDto<ResultInsertNewProductModelDto> InsertNewProductModel(NewProductModelFrm request)
    {
        bool checkExistBarCode = _context.ProductModels.Any(a => a.MainBarcode == request.MainBarcode);
        if (!checkExistBarCode)
        {
            Guid productModelId = Guid.NewGuid();

            clsProductModel? productModelWithoutModel = _context.ProductModels.FirstOrDefault(x => x.Name.ToLower().Contains("withoutmodel")
                && x.ProductId == request.ProductId);
            //در صورتی که بدون مدلی وجود داشته، مدل جدید درج نمیشود، بدون مدل ویرایش میگردد
            if (productModelWithoutModel != null)
            {
                productModelId = productModelWithoutModel.ID;
                productModelWithoutModel.UpdateDateTime = _now;
                productModelWithoutModel.UpdaterId = _userId;
                productModelWithoutModel.Name = request.Name;
                productModelWithoutModel.JpProductId = request.JpProductId;
                productModelWithoutModel.KeyWord = request.KeyWord;
                productModelWithoutModel.Description = request.Description;
                productModelWithoutModel.MainBarcode = request.MainBarcode;
                productModelWithoutModel.AdditionalCode = GetAdditionalCodeForProductModelInsert(request.ProductId);
            }
            else
            {
                clsProductModel productModel = new clsProductModel()
                {
                    ID = productModelId,
                    ProductId = request.ProductId,
                    Name = request.Name,
                    ProfitRate = request.ProfitRate,
                    ProfitRateTypeId = request.ProfitRateTypeId,
                    JpProductId = request.JpProductId,
                    KeyWord = request.KeyWord,
                    Description = request.Description,
                    MainBarcode = request.MainBarcode,
                    AdditionalCode = GetAdditionalCodeForProductModelInsert(request.ProductId),
                    InsertDateTime = _now,
                    CreatorId = _userId
                };
                _context.ProductModels.Add(productModel);
            }

            //foreach (var item in request.lstProductModelBarCode)
            //{
            //    clsProductModelBarcode productModelBarcode = new clsProductModelBarcode()
            //    {
            //        ProductModelId = productModelId,
            //        Barcode = item.BarCode,
            //        BarcodeName = item.Name,
            //        Description = item.Description
            //    };
            //    _context.ProductModelBarcodes.Add(productModelBarcode);
            //}

            foreach (var item in request.lstProductModelOffCommission)
            {
                clsProductModelOffCommission productModelOffCommission = new clsProductModelOffCommission()
                {
                    ProductModelId = productModelId,
                    TypeId = item.TypeId,
                    Value = item.Value,
                    ValueTypeId = item.ValueTypeId,
                    FromDate = _now,
                    CreatorId = _userId,
                    InsertDateTime = _now
                };
                _context.ProductModelOffCommissions.Add(productModelOffCommission);
            }
            if (request.lstProductModelUnit.Count != 0)
            {
                int intCountIsDefault = 0;
                bool blnIsDefault = false;
                foreach (var Item in request.lstProductModelUnit)
                {
                    Guid productModeUnitlId = Guid.NewGuid();

                    //هر مدل محصول بایستی فقط یک واحد به عنوان پیش فرض داشته یاشد
                    bool blnSetIsDefault = Item.IsDefault != null ? Item.IsDefault.Value : false;
                    if (blnSetIsDefault)
                        intCountIsDefault++;

                    if (intCountIsDefault == 1)
                    {
                        blnIsDefault = true;
                    }
                    else
                        blnIsDefault = false;

                    clsProductModelUnit productModelUnit = new clsProductModelUnit()
                    {
                        ID = productModeUnitlId,
                        Count = Item.Count,
                        UnitId = Item.UnitId,
                        Level = Item.Level,
                        LevelNumRelativeToLevel = Item.LevelNumRelativeToLevel,
                        ProductModelId = productModelId,
                        FromDate = _now,
                        CreatorId = _userId,
                        InsertDateTime = _now,
                        IsDefault = blnIsDefault
                    };
                    _context.ProductModelUnits.Add(productModelUnit);

                    if (Item.ProductModelUnitSize.Length != 0 || Item.ProductModelUnitSize.Width != 0 ||
                        Item.ProductModelUnitSize.Height != 0 || Item.ProductModelUnitSize.Weight != 0 ||
                        Item.ProductModelUnitSize.Volume != 0)
                    {
                        clsProductModelUnitSize productModelUnitSize = new clsProductModelUnitSize()
                        {
                            ProductModelUnitId = productModeUnitlId,
                            length = Item.ProductModelUnitSize.Length == 0 ? 1 : Item.ProductModelUnitSize.Length,
                            Width = Item.ProductModelUnitSize.Width == 0 ? 1 : Item.ProductModelUnitSize.Width,
                            Height = Item.ProductModelUnitSize.Height == 0 ? 1 : Item.ProductModelUnitSize.Height,
                            Weight = Item.ProductModelUnitSize.Weight == 0 ? 1 : Item.ProductModelUnitSize.Weight,
                            Volume = Item.ProductModelUnitSize.Volume == 0 ? 1 : Item.ProductModelUnitSize.Volume,
                            FromDate = _now,
                            CreatorId = _userId,
                            InsertDateTime = _now
                        };
                        _context.ProductModelUnitSizes.Add(productModelUnitSize);
                    }
                }
            }

            //if (request.ProductModelSize.Length != 0 || request.ProductModelSize.Width != 0 ||
            //    request.ProductModelSize.Height != 0 || request.ProductModelSize.Weight != 0 ||
            //    request.ProductModelSize.Volume != 0)
            //{
            //    clsProductModelSize productModelSize = new clsProductModelSize()
            //    {
            //        ProductModelId = productModelId,
            //        length = request.ProductModelSize.Length == 0 ? 1 : request.ProductModelSize.Length,
            //        Width = request.ProductModelSize.Width == 0 ? 1 : request.ProductModelSize.Width,
            //        Height = request.ProductModelSize.Height == 0 ? 1 : request.ProductModelSize.Height,
            //        Weight = request.ProductModelSize.Weight == 0 ? 1 : request.ProductModelSize.Weight,
            //        Volume = request.ProductModelSize.Volume == 0 ? 1 : request.ProductModelSize.Volume,
            //        FromDate = DateTime.Now
            //    };
            //    _context.ProductModelSizes.Add(productModelSize);
            //}
            _context.SaveChanges();

            return new ResultDto<ResultInsertNewProductModelDto>()
            {
                IsSuccess = true,
                Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",
                Data = new ResultInsertNewProductModelDto
                {
                    ProductModelId = productModelId,
                }
            };
        }
        else
        {
            string strMessage = "The Item BarCode Entered Is Duplicate";
            return new ResultDto<ResultInsertNewProductModelDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewProductModelDto()
            };
        }
    }
}