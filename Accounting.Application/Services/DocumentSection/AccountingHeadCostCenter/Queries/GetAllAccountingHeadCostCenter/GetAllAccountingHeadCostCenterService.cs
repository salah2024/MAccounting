using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAllAccountingHeadCostCenter;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAllAccountingHeadCostCenter;



public class GetAllAccountingHeadCostCenterService: IGetAllAccountingHeadCostCenterService
{
    private readonly IDataBaseContext _context;

    public GetAllAccountingHeadCostCenterService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllAccountingHeadCostCenterDto>> GetAllAccountingHeadCostCenter(RequestGetAllAccountingHeadCostCenterDto request)
    {
        try
        {
            int rowsCount = 0;
            var result = _context.AccountingHeadCostCenters.Where(a => a.IsDeleted == false).Select(x =>
                new ResultGetAllAccountingHeadCostCenterDto()
                {
                    AccountingHeadId = x.AccountingHeadId,
                    CostCenterId = x.CostCenterId
                }).AsQueryable();
            if (result.Count() > 0)
            {
                List<ResultGetAllAccountingHeadCostCenterDto> resultGetAllAccountingHeadCost =
                    result.ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
                return new ResultDto<List<ResultGetAllAccountingHeadCostCenterDto>>()
                {
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    Data = resultGetAllAccountingHeadCost
                };
            }
            else
            {
                return new ResultDto<List<ResultGetAllAccountingHeadCostCenterDto>>()
                {
                    IsSuccess = false,
                    Message = "No record found",
                    Data = new List<ResultGetAllAccountingHeadCostCenterDto>()
                };
            }
        }
        catch (Exception e)
        {
            return new ResultDto<List<ResultGetAllAccountingHeadCostCenterDto>>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new List<ResultGetAllAccountingHeadCostCenterDto>()
            };
        }

    }
}