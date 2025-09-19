using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Order.Queries.StoreGetUserOrder;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.Store.Order.Queries.StoreGetUserOrder;

public class StoreGetUserOrderService : IStoreGetUserOrderService
{
    private IDataBaseContext _context;

    public StoreGetUserOrderService(IDataBaseContext context)
    {
        _context = context;
    }

    private string CalculateAllFactorPrice(List<ProductModelForGetUserOrderDetailsDto> lstPM)
    {
        decimal dAllPrice = 0;
        foreach (var item in lstPM)
        {
            dAllPrice += item.dSellPrice * item.Count;
        }
        return string.Format("{0:#,###0.#}", dAllPrice);
    }

    private List<clsCategory> GetAllParent(List<Guid> Ids)
    {
        List<clsCategory> lstCategory = _context.Categories
            .Where(Cat => Ids.Contains(Cat.ID) || Cat.Children.Any(m => Cat.ID == m.ParentId))
            .ToList().Where(x => Ids.Contains(x.ID)).ToList();
        return lstCategory;
    }

    private string GetAllParentString(clsCategory Category, List<string> lst)
    {
        if (Category.ParentId != null)
        {
            lst.Add(Category.Name);
            GetAllParentString(Category.Category, lst);
        }
        else
            lst.Add(Category.Name);

        string strName = "";
        if (lst.Count > 1)
        {
            for (int i = lst.Count - 1; i >= 0; i--)
            {
                if ((i - 1) < 0)
                    strName += lst[i];
                else
                    strName += lst[i] + " / ";
            }
        }
        return strName;
    }

    public ResultDto<List<ResultGetUserOrderDetailsDto>> StoreGetUserOrder(RequestGetUserOrderDetailsDto Request)
    {
        clsBaseInfo BISourceRequest =
            _context.BaseInfos.FirstOrDefault(x => x.BaseInfoType.Name.ToLower() == "sourcerequest" &&
                                                   (x.Name == "storewebsite"));
        int rowsCount = 0;
        var SellFactor = _context.SellFactors.Where(x => x.SourceRequestId == BISourceRequest.ID)
            .OrderByDescending(x=>x.InsertDateTime)
            .Select(x => new ResultGetUserOrderDetailsDto
            {
                Id = x.ID,
                UserRequester = x.UserBuyer.FirstName + " " + x.UserBuyer.LastName,
                InsertDate = x.InsertDateTime,
                Confirm = x.Confirm,
                Code = x.Code,
                lstPM = x.ProductModelSellFactors.Select(PMSF => new ProductModelForGetUserOrderDetailsDto
                {
                    Barcode = PMSF.ProductModelStock.ProductModel.MainBarcode,
                    AdditionalCode = PMSF.ProductModelStock.ProductModel.AdditionalCode,
                    CategoryId = PMSF.ProductModelStock.ProductModel.Product.CategoryId,
                    //ProductId = PMSF.ProductModel.ProductId,
                    ProductModelMediaId = PMSF.ProductModelStock.ProductModel.ProductModelMedias != null ?
                        PMSF.ProductModelStock.ProductModel.ProductModelMedias.OrderBy(x => x.Order).Select(x => x.ID).FirstOrDefault() : null,
                    ProductName = PMSF.ProductModelStock.ProductModel.Product.Name,
                    ProductModelName = PMSF.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? "" : PMSF.ProductModelStock.ProductModel.Name,
                    //FileName = PMSF.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                    //FilePath = PMSF.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                    Off = PMSF.Off,
                    OffTypeName = PMSF.OffType.Name,
                    //Off = PMSF.ProductModel.ProductModelStockOffInDates.Where(x => x.FromDate <= DateTime.Now && x.ToDate > DateTime.Now
                    //      && (x.UseFor.Name.ToLower() == "store" || x.UseFor.Name.ToLower() == "allsystem"))
                    //.OrderBy(x => x.Unit.Order).Select(xx => new OffProductModelStockForGetUserOrderDetailsDto
                    //{
                    //    OffValue = xx.OffValue,
                    //    OffTypeName = xx.OffType.Name,
                    //    UnitName = xx.Unit.Name
                    //}).ToList(),
                    lstProductModelUnitForStoreProductDetails = PMSF.ProductModelStock.ProductModel.ProductModelUnits
                        .Where(xx => xx.IsActive == true).OrderBy(xx => xx.Level)
                        .Select(PMU => new ProductModelUnitForGetUserOrderDetailsDto
                        {
                            Count = PMU.Count,
                            Level = PMU.Level,
                            LevelNumRelativeToLevel = PMU.LevelNumRelativeToLevel,
                            UnitId = PMU.UnitId,
                            UnitName = PMU.BaseInfo.Name,
                        }).ToList(),
                    ProductionDate = PMSF.ProductModelStock.ProductDate,
                    ExpireDate = PMSF.ProductModelStock.ExpireDate,
                    Count = PMSF.Count,
                    dSellPrice = PMSF.SellPrice,
                    SellPrice = string.Format("{0:#,###0.#}", PMSF.SellPrice),
                    AllSellPrice = string.Format("{0:#,###0.#}", (PMSF.SellPrice * PMSF.Count)),
                    lstPropertySubPropertyNames =
                        PMSF.ProductModelStock.ProductModelStockPropertySubProperties.Select(PMSFPS => new StoreGetUserOrderProductModelPropertySubPropertyStringDto
                        {
                            PropertyId = PMSFPS.PropertySubProperty.PropertyId,
                            PropertyName = PMSFPS.PropertySubProperty.Property.Name,
                            SubPropertyName = PMSFPS.PropertySubProperty.SubProperty.Name,
                        }).ToList()
                }).ToList()
            }).AsEnumerable().ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

        foreach (var item in SellFactor)
        {
            item.AllFactorPrice = CalculateAllFactorPrice(item.lstPM);
            List<Guid> lstCategoryIds = new List<Guid>();
            foreach (var category in item.lstPM)
            {
                lstCategoryIds.Add(category.CategoryId);
            }
            List<clsCategory> lstCategory = GetAllParent(lstCategoryIds);
            foreach (var item1 in item.lstPM)
            {
                item1.AllCategoryName =
                    GetAllParentString(lstCategory.Where(x => x.ID == item1.CategoryId).FirstOrDefault(), new List<string>());
                item1.ProductModelShowName =
                    item1.ProductName + (item1.ProductModelName.Trim() != "" ? " / " + item1.ProductModelName : "");
            }
        }
        string strMessage = ConstantKeys.ListMessageCorrectly; //"the list was return correctly";
        return new ResultDto<List<ResultGetUserOrderDetailsDto>>()
        {
            Data = SellFactor,
            IsSuccess = true,
            Message = strMessage,
            ListCount = SellFactor.Count
        };
    }
}