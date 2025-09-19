using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;

public class GetAllSellFactorReturnService(IDataBaseContext context) : IGetAllSellFactorReturnService
{
    private readonly IDataBaseContext _context = context;
    public ResultDto<List<ResultGetAllSellFactorReturnDto>> GetAllSellFactorReturn(RequestGetAllSellFactorReturnDto Request)
    {
        int rowsCount = 0;
        var qry = _context.SellFactorReturns.OrderBy(x => x.InsertDateTime).Include(x => x.sellFactor).Select(x => new ResultGetAllSellFactorReturnDto
        {
            Id = x.ID,
            SellFactorCode = x.sellFactor.Code,
            BuyerName = x.sellFactor.UserBuyer != null ? x.sellFactor.UserBuyer.FirstName + " - " + x.sellFactor.UserBuyer.LastName : "",
            SellFactorDate = x.sellFactor.RecieptDate,
            Confirm = x.Confirm,
        }).AsQueryable();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllSellFactorReturnDto> lstSellFactorReturn = new List<ResultGetAllSellFactorReturnDto>();
        if (lstSellFactorReturn != null)
        {
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qry = qry.Where(x => x.SellFactorCode.Contains(strSearchValue));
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
                                qry = qry.Where(x => x.SellFactorCode.Contains(strSearchValue));
                                break;
                            }

                        default:
                            break;
                    }
                }
                lstSellFactorReturn = qry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }

            string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
            return new ResultDto<List<ResultGetAllSellFactorReturnDto>>()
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
            return new ResultDto<List<ResultGetAllSellFactorReturnDto>>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}
