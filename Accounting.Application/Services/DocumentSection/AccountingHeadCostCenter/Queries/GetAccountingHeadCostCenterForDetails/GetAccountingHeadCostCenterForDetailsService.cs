using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForDetails;



public class GetAccountingHeadCostCenterForDetailsService: IGetAccountingHeadCostCenterForDetailsService
{
    private readonly IDataBaseContext _context;

    public GetAccountingHeadCostCenterForDetailsService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAccountingHeadCostCenterForGroupDetailsDto> GetAccountingHeadCostCenterForDetails(RequestGetAccountingHeadCostCenterForDetailsDto request)
    {
        try
        {
            var qurAccountingHeadCostCenter = _context.AccountingHeadCostCenters
                .Where(a => a.ID == request.AccountingHeadCostCenterId)
                .Select(x => new ResultGetAccountingHeadCostCenterForGroupDetailsDto()
                {
                    AccountingHeadId = x.AccountingHeadId,
                    CostCenterId = x.CostCenterId
                }).AsQueryable();
            if (qurAccountingHeadCostCenter.Count() > 0)
            {
                ResultGetAccountingHeadCostCenterForGroupDetailsDto resultGetAccountingHeadCost = qurAccountingHeadCostCenter.FirstOrDefault();
                return new ResultDto<ResultGetAccountingHeadCostCenterForGroupDetailsDto>()
                {
                    IsSuccess = true,
                    Message = "The record found",
                    Data = resultGetAccountingHeadCost
                };
            }
            else
            {
                return new ResultDto<ResultGetAccountingHeadCostCenterForGroupDetailsDto>()
                {
                    IsSuccess = false,
                    Message = "The record was not found",
                    Data = new ResultGetAccountingHeadCostCenterForGroupDetailsDto()
                };
            }
        }
        catch (Exception e)
        {
            return new ResultDto<ResultGetAccountingHeadCostCenterForGroupDetailsDto>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new ResultGetAccountingHeadCostCenterForGroupDetailsDto()
            };
        }
    }
}