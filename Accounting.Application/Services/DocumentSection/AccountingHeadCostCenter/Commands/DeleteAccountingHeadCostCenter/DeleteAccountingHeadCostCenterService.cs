using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Commands.DeleteAccountingHeadCostCenter;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Commands.DeleteAccountingHeadCostCenter;



public class DeleteAccountingHeadCostCenterService : IDeleteAccountingHeadCostCenterService
{
    private readonly IDataBaseContext _context;

    public DeleteAccountingHeadCostCenterService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteAccountingHeadCostCenter(RequestDeleteAccountingHeadCostCenterDto request)
    {

        var result = _context.AccountingHeadCostCenters
            .FirstOrDefault(a => a.ID == request.AccountingHeadCostCenterId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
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