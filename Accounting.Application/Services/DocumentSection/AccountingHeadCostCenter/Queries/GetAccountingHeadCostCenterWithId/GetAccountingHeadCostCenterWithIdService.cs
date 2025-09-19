using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterWithId;



public class GetAccountingHeadCostCenterWithIdService: IGetAccountingHeadCostCenterWithIdService
{
    private readonly IDataBaseContext _context;

    public GetAccountingHeadCostCenterWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAccountingHeadCostCenterWithIdDto> GetAccountingHeadCostCenterWithId(RequestGetAccountingHeadCostCenterWithIdDto request)
    {
        try
        {
            var qryAccountingHeadCostCenter = _context.AccountingHeadCostCenters
                .Where(a => a.ID == request.AccountingHeadCostCenterId).Select(x =>
                    new ResultGetAccountingHeadCostCenterWithIdDto()
                    {
                        AccountingHeadId = x.AccountingHeadId,
                        CostCenterId = x.CostCenterId
                    }).AsQueryable();
            if (qryAccountingHeadCostCenter.Count() != 0)
            {
                ResultGetAccountingHeadCostCenterWithIdDto resultGetAccountingHeadCost = qryAccountingHeadCostCenter.FirstOrDefault();
                {
                    return new ResultDto<ResultGetAccountingHeadCostCenterWithIdDto>()
                    {
                        IsSuccess = true,
                        Message = "The record found",
                        Data = resultGetAccountingHeadCost
                    };
                }
            }
            else
            {
                return new ResultDto<ResultGetAccountingHeadCostCenterWithIdDto>()
                {
                    IsSuccess = false,
                    Message = "The record was not found",
                    Data = new ResultGetAccountingHeadCostCenterWithIdDto()
                };
            }
        }
        catch (Exception e)
        {
            return new ResultDto<ResultGetAccountingHeadCostCenterWithIdDto>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new ResultGetAccountingHeadCostCenterWithIdDto()
            };
        }
    }
}