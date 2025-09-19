using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Commands.ArrangementAllCategoryCode;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.Category.Commands.ArrangementAllCategoryCode;

public class ArrangementAllCategoryCodeService : IArrangementAllCategoryCodeService
{
    private IDataBaseContext _context;

    public ArrangementAllCategoryCodeService(IDataBaseContext context)
    {
            _context = context;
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
    public ResultDto ArrangementAllCategoryCode(ArrangementAllCategoryCodeDto Request)
    {
            var result = _context.Categories.FirstOrDefault(c => c.ID == Request.CategoryId);
            if (result != null)
            {
                string Code = result.Code;
                ChangeAllChild(result.ID, Code);
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Arrangement category was successful"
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
}