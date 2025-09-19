using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Queries.GetAllCostCenterWithAccountingHeadIdForDocumentDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.AccountingHeadCostCenter;

public class GetAllCostCenterWithAccountingHeadIdForDocumentDetailsService: IGetAllCostCenterWithAccountingHeadIdForDocumentDetailsService
{
    private readonly IDataBaseContext _context;

    public GetAllCostCenterWithAccountingHeadIdForDocumentDetailsService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto>> GetAllCostCenterWithAccountingHeadIdForDocumentDetails(RequestGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto request)
    {
        try
        {
            var result = _context.AccountingHeadCostCenters.Where(a => a.AccountingHeadId == request.AccountingHeadId).Select(x =>
                new ResultGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto()
                {
                    CostCenterId = x.CostCenterId,
                    CostCenterName = x.CostCenter.Name
                }).ToList();

            List<ResultGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto> resultGetAllAccountingHeadCost =
                result;
            return new ResultDto<List<ResultGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = resultGetAllAccountingHeadCost
            };
        }
        catch (Exception e)
        {
            return new ResultDto<List<ResultGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto>>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new List<ResultGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto>()
            };
        }

    }
}

public class RequestGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto
{
    public Guid AccountingHeadId { get; set; }
}

public class ResultGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto
{
    public Guid CostCenterId { get; set; }
    public string CostCenterName { get; set; }
}