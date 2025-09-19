using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.UpdateAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.UpdateAccountingHeadRole;

public class UpdateAccountingHeadRoleService: IUpdateAccountingHeadRoleService
{
    private readonly IDataBaseContext _context;

    public UpdateAccountingHeadRoleService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateAccountingHeadRole(UpdateAccountingHeadRoleFrm reqFrm)
    {
        try
        {
            var qurAccountingHeadRole =
                _context.AccountingHeadRoles.Where(a => a.ID == reqFrm.AccountingHeadRoleId);
            if (qurAccountingHeadRole.Count() != 0)
            {
                var result = qurAccountingHeadRole.SingleOrDefault();
                result.RoleId = reqFrm.RoleId;
                result.AccountingHeadId = reqFrm.AccountingHeadId;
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