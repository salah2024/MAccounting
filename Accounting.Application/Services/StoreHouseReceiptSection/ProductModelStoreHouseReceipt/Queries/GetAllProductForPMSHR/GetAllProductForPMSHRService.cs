using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductForPMSHR;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductForPMSHR;

public class GetAllProductForPMSHRService(IDataBaseContext context) : IGetAllProductForPMSHRService
{
    private readonly IDataBaseContext _context= context;

    public ResultDto<List<ResultGetAllProductForPMSHRDto>> GetAllProductList(RequestGetAllProductForPMSHRDto Request)
    {
        bool blnHasChild = _context.Categories.Any(xx => xx.ParentId == Request.CategoryId);
        if (!blnHasChild)
        {
            List<ResultGetAllProductForPMSHRDto> lstAllProducts = _context.Products.Where(x => x.CategoryId == Request.CategoryId
                    && x.IsActive == true)
                .Select(x => new ResultGetAllProductForPMSHRDto()
                {
                    ProductId = x.ID,
                    Name = x.Name,
                    Code = x.Code,
                }).ToList();

            string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
            return new ResultDto<List<ResultGetAllProductForPMSHRDto>>()
            {
                Data = lstAllProducts,
                IsSuccess = true,
                Message = strMessage,
                ListCount = lstAllProducts.Count
            };
        }
        else
        {
            string strMessage = "the category selected not node";
            return new ResultDto<List<ResultGetAllProductForPMSHRDto>>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}