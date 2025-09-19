using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.DeleteAccountingHeadRole;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.DeleteAccountingHeadRole;

public class DeleteAccountingHeadRoleService: IDeleteAccountingHeadRoleService
{
    private readonly IDataBaseContext _context;

    public DeleteAccountingHeadRoleService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteAccountingHeadRole(RequestDeleteAccountingHeadRoleDto request)
    {
        try
        {
            var qurAccountingHeadRole = _context.AccountingHeadRoles.Where(a => a.ID == request.AccountingHeadRoleId);
            if (qurAccountingHeadRole.Count() != 0)
            {
                var result = qurAccountingHeadRole.FirstOrDefault();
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