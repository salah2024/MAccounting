using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRoleDate.Commands.DeleteAccountingHeadRoleDate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.DeleteAccountingHeadRoleDate;

public class DeleteAccountingHeadRoleDateService: IDeleteAccountingHeadRoleDateService
{
    private IDataBaseContext _context;

    public DeleteAccountingHeadRoleDateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteAccountingHeadRoleDate(RequestDeleteAccountingHeadRoleDateDto request)
    {
        try
        {
            var qurAccountingHeadRoleDate =
                _context.AccountingHeadRolesDates.SingleOrDefault(a => a.ID == request.AccountingHeadRoleDateId);
            if (qurAccountingHeadRoleDate != null)
            {
                qurAccountingHeadRoleDate.IsDeleted = true;
                qurAccountingHeadRoleDate.RemoveDateTime = DateTime.Now;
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
        catch (Exception e)
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "An error occurred while deleting"
            };
        }
    }
}