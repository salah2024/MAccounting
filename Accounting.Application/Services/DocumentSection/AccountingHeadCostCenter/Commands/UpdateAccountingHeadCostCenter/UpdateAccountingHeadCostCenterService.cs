using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Commands.UpdateAccountingHeadCostCenter;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Commands.UpdateAccountingHeadCostCenter;



public class UpdateAccountingHeadCostCenterService : IUpdateAccountingHeadCostCenterService
{
    private readonly IDataBaseContext _context;

    public UpdateAccountingHeadCostCenterService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateAccountingHeadCostCenter(UpdateAccountingHeadCostCenterFrm request)
    {
        var qurAccountingHeadCostCenter =
            _context.AccountingHeadCostCenters.Where(a => a.ID == request.AccountingHeadCostCenterId);
        if (qurAccountingHeadCostCenter.Count() != 0)
        {
            var result = qurAccountingHeadCostCenter.FirstOrDefault();
            result.AccountingHeadId = request.AccountingHeadId;
            result.CostCenterId = request.CostCenterId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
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