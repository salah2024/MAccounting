using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateCategoryParent;
using Accounting.Application.Services.ProductSection.Category.Forms.UpdateCategoryParent;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.ProductSection.Category.Commands.UpdateCategoryParent;

public class UpdateCategoryParentService : IUpdateCategoryParentService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateCategoryParentService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private void ChangeAllChild(Guid CategoryId, string strCode)
    {
        var AllChildCurrentCat = _context.Categories.OrderBy(x => x.Code).Where(x => x.ParentId == CategoryId).ToList();
        int intCurrentCode = 1;
        if (AllChildCurrentCat.Count != 0)
        {
            string strChildCurrentCatZero = "";
            if (AllChildCurrentCat.Count > 99)
                strChildCurrentCatZero = 000.ToString();
            else
                strChildCurrentCatZero = 00.ToString();

            foreach (var item in AllChildCurrentCat)
            {
                string strNewCode = "";
                strNewCode = strCode + intCurrentCode.ToString(strChildCurrentCatZero);
                item.Code = strNewCode;

                intCurrentCode++;
                bool HasChild = _context.Categories.Any(x => x.ParentId == item.ID);
                if (HasChild)
                {
                    ChangeAllChild(item.ID, strNewCode);
                }
                else
                {
                    var AllProduct = _context.Products.OrderBy(x => x.Code).Where(x => x.CategoryId == item.ID).ToList();
                    int intCurrentProCode = 1;
                    string strZero = "";
                    if (AllProduct.Count > 9_999)
                        strZero = 00_000.ToString();
                    else
                        strZero = 0_000.ToString();

                    foreach (var Pro in AllProduct)
                    {
                        string strProCode = "";
                        strProCode = strNewCode + intCurrentProCode.ToString(strZero);
                        Pro.Code = strProCode;
                        intCurrentProCode++;

                        int intCurrentProductModelCode = 1;
                        var AllProductModel = _context.ProductModels.OrderBy(x => x.MainBarcode).Where(x => x.ProductId == Pro.ID).ToList();

                        string strPMZero = "";
                        if (AllProductModel.Count > 99)
                            strPMZero = 000.ToString();
                        else
                            strPMZero = 00.ToString();

                        foreach (var ProductModel in AllProductModel)
                        {
                            string strProductModelCode = "";
                            strProductModelCode = strProCode + intCurrentProductModelCode.ToString(strPMZero);
                            ProductModel.MainBarcode = strProductModelCode;
                            intCurrentProductModelCode++;
                        }
                    }
                }
            }
        }
        else
        {
            var AllProduct = _context.Products.OrderBy(x => x.Code).Where(x => x.CategoryId == CategoryId).ToList();
            int intCurrentProCode = 1;
            string strZero = "";
            if (AllProduct.Count > 9_999)
                strZero = 00_000.ToString();
            else
                strZero = 0_000.ToString();

            foreach (var Pro in AllProduct)
            {
                string strProCode = "";

                strProCode = strCode + intCurrentProCode.ToString(strZero);
                Pro.Code = strProCode;

                intCurrentProCode++;
                int intCurrentProductModelCode = 1;
                var AllProductModel = _context.ProductModels.OrderBy(x => x.MainBarcode).Where(x => x.ProductId == Pro.ID).ToList();

                string strPMZero = "";
                if (AllProductModel.Count > 99)
                    strPMZero = 000.ToString();
                else
                    strPMZero = 00.ToString();

                foreach (var ProductModel in AllProductModel)
                {
                    string strProductModelCode = "";
                    strProductModelCode = strProCode + intCurrentProductModelCode.ToString(strPMZero);
                    ProductModel.MainBarcode = strProductModelCode;
                    intCurrentProductModelCode++;
                }
            }
        }
    }
    public ResultDto UpdateCategoryParent(UpdateCategoryParentFrm reqFrm)
    {
        RequestCheckValidParentIdForUpdateCategory request = new RequestCheckValidParentIdForUpdateCategory()
        {
            CategoryId = reqFrm.CategoryId,
            ParentId = reqFrm.ParentId,
        };
        CheckValidParentIdForUpdateCategory checkValidParentIdForUpdate = new CheckValidParentIdForUpdateCategory(_context, _appLogService);
        bool check = checkValidParentIdForUpdate.CheckIsParentInChildren(request);
        if (!check)
        {
            var result = _context.Categories.FirstOrDefault(c => c.ID == reqFrm.CategoryId);
            if (result != null)
            {
                var NewParent = _context.Categories.FirstOrDefault(x => x.ID == reqFrm.ParentId);
                var LastChildOfNewParent = _context.Categories.Where(x => x.ParentId == reqFrm.ParentId).OrderByDescending(x => x.Code).FirstOrDefault();
                if (LastChildOfNewParent != null)
                {
                    string Code = NewParent.Code;
                    string CodeLastChild = LastChildOfNewParent.Code;
                    int Len = CodeLastChild.Length - Code.Length;
                    if (Len >= 0)
                    {
                        string newCodeLastChild = CodeLastChild.Substring(Code.Length, Len);
                        long lngCodeLastChild = long.Parse(newCodeLastChild);
                        lngCodeLastChild++;
                        string strZero = "";
                        for (int i = 0; i < Len; i++)
                        {
                            strZero += "0";
                        }
                        string strNewCode = Code + lngCodeLastChild.ToString(strZero);
                        result.Code = strNewCode;
                        ChangeAllChild(result.ID, strNewCode);
                    }
                    else
                    {
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = "The code format is messed up"
                        };
                    }
                }

                result.ParentId = reqFrm.ParentId;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "the parent update was successful"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "The record was not found"
                };
            }
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "It is not possible to move, the sent parent is one of the children of the item"//امکان جابجایی وجود ندارد، والد ارسالی جزو فرزندان آیتم میباشد
            };
        }
    }
}