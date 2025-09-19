using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRoleDate.Commands.UpdateAccountingHeadRoleDate;
using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.UpdateAccountingHeadRoleDate;

public class UpdateAccountingHeadRoleDateService: IUpdateAccountingHeadRoleDateService
{
    private IDataBaseContext _context;

    public UpdateAccountingHeadRoleDateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateAccountingHeadRoleDate(UpdateAccountingHeadRoleDateFrm reqFrm)
    {
        try
        {
            var reqAccountingHeadRoleDate =
                _context.AccountingHeadRolesDates.Where(a => a.ID == reqFrm.AccountingHeadRoleDateId);
            if (reqAccountingHeadRoleDate.Count() != 0)
            {
                var result = reqAccountingHeadRoleDate.SingleOrDefault();
                result.AccountingHeadRoleId = reqFrm.AccountingHeadRoleId;
                result.FromDate = reqFrm.FromDate;
                result.ToDate = reqFrm.ToDate;
                result.DaysNum = reqFrm.DaysNum;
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
        catch (Exception e)
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "Error In System"
            };
        }
    }
}