using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForUpdate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForUpdate;



public class GetAccountingHeadCostCenterForUpdateService: IGetAccountingHeadCostCenterForUpdateService
{
    private readonly IDataBaseContext _context;

    public GetAccountingHeadCostCenterForUpdateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAccountingHeadCostCenterForUpdateDto> GetAccountingHeadCostCenterForUpdate(RequestGetAccountingHeadCostCenterForUpdateDto request)
    {
        try
        {
            var qurAccountingHeadCostCenter = _context.AccountingHeadCostCenters
                .Where(a => a.ID == request.AccountingHeadCostCenterId)
                .Select(x => new ResultGetAccountingHeadCostCenterForUpdateDto()
                {
                    AccountingHeadId = x.AccountingHeadId,
                    CostCenterId = x.CostCenterId
                }).AsQueryable();
            if (qurAccountingHeadCostCenter.Count() > 0)
            {
                ResultGetAccountingHeadCostCenterForUpdateDto resultGetAccountingHeadCost = qurAccountingHeadCostCenter.FirstOrDefault();
                return new ResultDto<ResultGetAccountingHeadCostCenterForUpdateDto>()
                {
                    IsSuccess = true,
                    Message = "The record found",
                    Data = resultGetAccountingHeadCost
                };
            }
            else
            {
                return new ResultDto<ResultGetAccountingHeadCostCenterForUpdateDto>()
                {
                    IsSuccess = false,
                    Message = "The record was not found",
                    Data = new ResultGetAccountingHeadCostCenterForUpdateDto()
                };
            }
        }
        catch (Exception e)
        {
            return new ResultDto<ResultGetAccountingHeadCostCenterForUpdateDto>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new ResultGetAccountingHeadCostCenterForUpdateDto()
            };
        }
    }
}