using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllProductModel;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.StoreHouse;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModel;

public class GetAllProductModelService(IDataBaseContext _context, IHttpContextAccessor httpContextAccessor) : IGetAllProductModelService
{
    private readonly IDataBaseContext context = _context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    private List<PropertySubPropertiesForGetAllProductModelDto> GetAllPropertySubProperties(List<PSPForGetAllProductModelDto> lstProductModelPropertySubProperties)
    {
        List<PropertySubPropertiesForGetAllProductModelDto> lstPSFGAPM = new List<PropertySubPropertiesForGetAllProductModelDto>();
        foreach (var item in lstProductModelPropertySubProperties)
        {
            if (!lstPSFGAPM.Any(x => x.PropertyId == item.PropertyId))
            {
                PropertySubPropertiesForGetAllProductModelDto PSP
                    = new PropertySubPropertiesForGetAllProductModelDto()
                    {
                        PropertyId = item.PropertyId,
                        PropertyName = item.PropertyName,
                        lstSubAttributes = new List<string>()
                        {
                            item.SubPropertyName
                        }
                    };
                lstPSFGAPM.Add(PSP);
            }
            else
            {
                PropertySubPropertiesForGetAllProductModelDto PSP =
                    lstPSFGAPM.Where(x => x.PropertyId == item.PropertyId).FirstOrDefault();
                PSP.lstSubAttributes.Add(item.SubPropertyName);
            }
        }
        return lstPSFGAPM;
    }

    private List<string> GetStorehouse(Guid? StorehouseId, List<string> lst)
    {
        clsStorehouse Storehouse = _context.Storehouses.Where(x => x.ID == StorehouseId).FirstOrDefault();
        if (Storehouse.ParentId != null)
        {
            lst.Add(Storehouse.Name);
            return GetStorehouse(Storehouse.ParentId, lst);
        }
        else
        {
            lst.Add(Storehouse.Name);
            return lst;
        }
    }
    private List<string> GetStorehouseName(List<Guid> lstStorehouseIds)
    {
        List<string> lstStorehouseName = new List<string>();
        foreach (var item in lstStorehouseIds)
        {
            List<string> lst = GetStorehouse(item, new List<string>());
            string str = "";
            for (int i = lst.Count - 1; i >= 0; i--)
            {
                if (i != 0)
                    str += lst[i] + " - ";
                else
                    str += lst[i];
            }
            lstStorehouseName.Add(str);
        }
        return lstStorehouseName;
    }

    public ResultDto<List<ResultGetAllProductModelDto>> GetAllProductModelList(RequestGetAllProductModelDto Request)
    {
        int rowsCount = 0;
        //Guid LanguageId = Guid.Parse(LangId);
        var qryGetAllProductModel = _context.ProductModels.OrderByDescending(x => x.InsertDateTime)
            //.Include(x => x.ProductModelUnits).ThenInclude(x => x.BaseInfo)
            //.Include(x=>x.ProductModelPropertySubProperties).ThenInclude(x=>x.PropertySubProperty)
            //.ThenInclude(x=>x.Property)
            //.Include(x => x.ProductModelPropertySubProperties).ThenInclude(x => x.PropertySubProperty)
            //.ThenInclude(x => x.SubProperty)
            //.Include(x=>x.ProductModelOffCommissions).ThenInclude(x=>x.BaseInfoType)
            //.Include(x => x.ProductModelOffCommissions).ThenInclude(x => x.BaseInfoValueType)
            .Where(x => x.ProductId == Request.ProductId)
            .Select(x => new ResultGetAllProductModelDto()
            {
                ProductModelPropertySubProperties = x.ProductModelPropertySubProperties
                    .Select(item => new PSPForGetAllProductModelDto
                    {
                        PropertyId = item.PropertySubProperty.PropertyId,
                        PropertyName = item.PropertySubProperty.Property.PropertyTranslates.FirstOrDefault() == null ?
                            item.PropertySubProperty.Property.Name :
                            item.PropertySubProperty.Property.PropertyTranslates.FirstOrDefault().Name,
                        SubPropertyName = item.PropertySubProperty.SubProperty.SubPropertyTranslates.FirstOrDefault() == null ?
                            item.PropertySubProperty.SubProperty.Name :
                            item.PropertySubProperty.SubProperty.SubPropertyTranslates.FirstOrDefault().Name
                    }).ToList(),
                ProductModelId = x.ID,
                Name = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                    x.Name.ToLower() == "withoutmodel" ? "-" : x.Name :
                    x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name,
                MainBarCode = x.MainBarcode,
                Description = x.ProductModelTranslates.FirstOrDefault() == null ? x.Description : x.ProductModelTranslates.FirstOrDefault().Description,
                KeyWord = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                    x.KeyWord : x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().KeyWord,
                InsertDateTime = x.InsertDateTime,
                FileName = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                FilePath = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                MediaTypeName = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
                ProductModelMediaId = x.ProductModelMedias.Select(x => x.ID).FirstOrDefault(),
                BaseUnitName = x.ProductModelUnits.Where(x => x.Level == 0).FirstOrDefault().BaseInfo.Name,
                lstStorehouseIds = x.ProductModelStorehouses.Select(x => x.StorehouseId).ToList(),
                lstMoreBarCodeForGetAllProductModels = x.ProductModelBarcodes != null ? x.ProductModelBarcodes.Select(PMB => new MoreBarCodeForGetAllProductModelDto
                {
                    BarCode = PMB.Barcode,
                    Name = PMB.BarcodeName
                }).ToList() : null,
                lstOffCommisstion = x.ProductModelOffCommissions.Where(x => x.IsActive == true).Select(OffCom => new ResultGetOffCommissionForAllProductModel
                {
                    TypeName = OffCom.BaseInfoType.Name,
                    ValueTypeName = OffCom.BaseInfoValueType.Name,
                    Value = OffCom.Value
                }).ToList(),
                lstProductModelUnits = x.ProductModelUnits.Where(PMUnit => PMUnit.IsActive == true)
                    .Select(PMUnitTemp => new
                    {
                        PrevLevel = x.ProductModelUnits.Where(PMU => PMU.IsActive == true
                                                                     && (PMU.Level == (PMUnitTemp.LevelNumRelativeToLevel))).FirstOrDefault(),
                        UnitsSize = PMUnitTemp.ProductModelUnitSizes.Where(x => x.IsActive == true),
                        Data = PMUnitTemp,
                    }).Select(PMUnit => new ProductModelUnitsForGetAllProductModelDto
                    {
                        Id = PMUnit.Data.ID,
                        UnitName = PMUnit.Data.BaseInfo.Name,
                        Count = PMUnit.Data.Count,
                        Level = PMUnit.Data.Level,
                        PrevLevelName = PMUnit.PrevLevel != null ? PMUnit.PrevLevel.BaseInfo.Name : "",
                        ProductModelUnitsSize = PMUnit.UnitsSize == null ? null : PMUnit.UnitsSize
                            .Select(PMUS => new ProductModelUnitsForGetAllProductModelSizeDto
                            {
                                Height = PMUS.Height,
                                Length = PMUS.length,
                                Volume = PMUS.Volume,
                                Weight = PMUS.Weight,
                                Width = PMUS.Width
                            }).FirstOrDefault()
                    }).OrderBy(x => x.Level).ToList(),
            }).AsQueryable();
        //.Select(x => new ResultGetAllProductModelDto
        //{
        //    ProductModelId = x.ProductModelId,
        //    Name = x.Name,
        //    MainBarCode = x.MainBarCode,
        //    InsertDateTime = x.InsertDateTime,
        //    Description = x.Description,
        //    KeyWord = x.KeyWord,
        //    //FileName = x.FileName,
        //    //FilePath = x.FilePath,
        //    //MediaTypeName = x.MediaTypeName,
        //    ProductModelMediaId=x.ProductModelMediaId,
        //    BaseUnitName = x.BaseUnitName,
        //    lstMoreBarCodeForGetAllProductModels = x.lstMoreBarCodeForGetAllProductModels,
        //    lstOffCommisstion = x.lstOffCommisstion,
        //    lstProductModelUnits = x.lstProductModelUnits,
        //    lstPropertySubPropertiesForGetAllProductModels = GetAllPropertySubProperties(x.ProductModelPropertySubProperties),
        //    lstStorehouseIds = x.lstStorehouseIds,
        //}).AsQueryable().AsSplitQuery();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue.ToLower();
        List<ResultGetAllProductModelDto> lstAllProductModels = new List<ResultGetAllProductModelDto>();
        if (qryGetAllProductModel != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstAllProductModels = lstAllProductModels.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qryGetAllProductModel = qryGetAllProductModel.Where(x => x.Name.ToLower().Contains(strSearchValue) || x.Description.ToLower().Contains(strSearchValue)
                    || x.MainBarCode.Contains(strSearchValue));
                lstAllProductModels = qryGetAllProductModel.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                            {
                                qryGetAllProductModel = qryGetAllProductModel.Where(x => x.Name.ToLower().Contains(strSearchValue));
                                break;
                            }
                        case "code":
                            {
                                qryGetAllProductModel = qryGetAllProductModel.Where(x => x.MainBarCode.Contains(strSearchValue));
                                break;
                            }
                        case "description":
                            {
                                qryGetAllProductModel = qryGetAllProductModel.Where(x => x.Description.ToLower().Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstAllProductModels = qryGetAllProductModel.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }

            foreach (var item in lstAllProductModels)
            {
                item.lstStorehouseNames = GetStorehouseName(item.lstStorehouseIds);
                item.lstPropertySubPropertiesForGetAllProductModels =
                    GetAllPropertySubProperties(item.ProductModelPropertySubProperties);
            }

            string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
            return new ResultDto<List<ResultGetAllProductModelDto>>()
            {
                Data = lstAllProductModels,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = ConstantKeys.ListErrorMessageOccurred;// "An error occurred while listing";
            return new ResultDto<List<ResultGetAllProductModelDto>>()
            {
                Data = new List<ResultGetAllProductModelDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}