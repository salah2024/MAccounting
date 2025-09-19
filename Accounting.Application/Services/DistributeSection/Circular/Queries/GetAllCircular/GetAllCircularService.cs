using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetAllCircular;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.Circular.Queries.GetAllCircular;

public class GetAllCircularService(IDataBaseContext context) : IGetAllCircularService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllCircularDto>>> GetAllCircular(RequestGetAllCircularDto Request)
    {
        int rowsCount = 0;
        var qryAllCircular = _context.Circulars.Include(x => x.SupplierCircular).ThenInclude(x => x.SupplierInfo).ThenInclude(x => x.UserInfo).OrderByDescending(x => x.InsertDateTime)
                                               .Include(x => x.Receiver)
            .Select(
                x => new ResultGetAllCircularDto()
                {
                    Id = x.ID,
                    CategoryId = x.CategoryId,
                    CategoryName = x.Category.Name,
                    ProductModelId = x.ProductModelId,
                    ProductModelName = x.ProductModel.Name,
                    ReceiverId = x.ReceiverId,
                    ReceiverName = x.Receiver.Name != null ? x.Receiver.Name : "",
                    SupplierCircularId = x.SupplierCircularId,
                    SupplierCircularName = x.SupplierCircular != null ? x.SupplierCircular.SupplierInfo.UserInfo.FirstName + " - " + x.SupplierCircular.SupplierInfo.UserInfo.LastName : "",
                }).AsQueryable();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllCircularDto> lstAllDocuments = new List<ResultGetAllCircularDto>();
        if (qryAllCircular != null)
        {
            if (strParameter.Length == 0)
            {
                lstAllDocuments = await qryAllCircular.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToListAsync();
            }
            else if (strParameter.Contains("All"))
            {
                qryAllCircular = qryAllCircular.Where(x => x.CategoryName.Contains(strSearchValue)
                                                        || x.ProductModelName.Contains(strSearchValue)
                                                        || x.ReceiverName.Contains(strSearchValue)
                                                        || x.SupplierCircularName.Contains(strSearchValue));
                lstAllDocuments = await qryAllCircular.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToListAsync();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "categoryname":
                            {
                                qryAllCircular = qryAllCircular.Where(x => x.CategoryName.Contains(strSearchValue));
                                break;
                            }
                        case "productmodelname":
                            {
                                qryAllCircular = qryAllCircular.Where(x => x.ProductModelName.Contains(strSearchValue));
                                break;
                            }
                        case "receivername":
                            {
                                qryAllCircular = qryAllCircular.Where(x => x.ReceiverName.Contains(strSearchValue));
                                break;
                            }
                        case "suppliercircularname":
                            {
                                qryAllCircular = qryAllCircular.Where(x => x.SupplierCircularName.Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstAllDocuments = await qryAllCircular.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToListAsync();
            }
            return new ResultDto<List<ResultGetAllCircularDto>>()
            {
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",//لیست بدرستی برگشت داده شد
                Data = lstAllDocuments,
                ListCount = rowsCount

            };
        }
        else
        {
            return new ResultDto<List<ResultGetAllCircularDto>>()
            {
                Data = new List<ResultGetAllCircularDto>(),
                IsSuccess = false,
                Message = ConstantKeys.ListErrorMessageOccurred //"An error occurred while listing",//خطا در لیست گیری صورت گرفت
            };
        }
    }
}