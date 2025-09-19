using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;

public class GetAllStoreHouseReceiptReturnService(IDataBaseContext context) : IGetAllStoreHouseReceiptReturnService
{
    private readonly IDataBaseContext _context = context;
    public ResultDto<List<ResultGetAllStoreHouseReceiptReturnDto>> GetAllStoreHouseReceiptReturn(RequestGetAllStoreHouseReceiptReturnDto Request)
    {
        int rowsCount = 0;
        var qry = _context.StoreHouseReceiptReturns.OrderBy(x => x.InsertDateTime).Include(x => x.storeHouseReceipt).Select(x => new ResultGetAllStoreHouseReceiptReturnDto
        {
            Id = x.ID,
            StoreHouseReceiptCode = x.storeHouseReceipt.Code,
            UserName = x.storeHouseReceipt.UserInfo != null ? x.storeHouseReceipt.UserInfo.FirstName + " - " + x.storeHouseReceipt.UserInfo.LastName : "",
            StoreHouseReceiptDate = x.storeHouseReceipt.ReceiptDate,
            Confirm = x.Confirm,
        }).AsQueryable();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllStoreHouseReceiptReturnDto> lstSellFactorReturn = new List<ResultGetAllStoreHouseReceiptReturnDto>();
        if (lstSellFactorReturn != null)
        {
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qry = qry.Where(x => x.StoreHouseReceiptCode.Contains(strSearchValue));
                lstSellFactorReturn = qry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "code":
                            {
                                qry = qry.Where(x => x.StoreHouseReceiptCode.Contains(strSearchValue));
                                break;
                            }

                        default:
                            break;
                    }
                }
                lstSellFactorReturn = qry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }

            string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
            return new ResultDto<List<ResultGetAllStoreHouseReceiptReturnDto>>()
            {
                Data = lstSellFactorReturn,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = ConstantKeys.ListErrorMessageOccurred; //"An error occurred while listing";
            return new ResultDto<List<ResultGetAllStoreHouseReceiptReturnDto>>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}