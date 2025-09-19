using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForUpdate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForUpdate;

public class GetAccountingHeadRoleForUpdateService: IGetAccountingHeadRoleForUpdateService
{
    private IDataBaseContext _context;

    public GetAccountingHeadRoleForUpdateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAccountingHeadRoleForUpdateDto> GetAccountingHeadRoleForUpdate(RequestGetAccountingHeadRoleForUpdateDto request)
    {
        try
        {
            var qurAccountingHeadRole = _context.AccountingHeadRoles.Where(a => a.ID == request.AccountingHeadRoleId)
                .Select(x => new ResultGetAccountingHeadRoleForUpdateDto()
                {
                    AccountingHeadId = x.AccountingHeadId,
                    RoleId = x.RoleId
                }).AsQueryable();
            if (qurAccountingHeadRole.Count() != 0)
            {
                ResultGetAccountingHeadRoleForUpdateDto resultGetAccountingHeadRole =
                    qurAccountingHeadRole.FirstOrDefault();
                return new ResultDto<ResultGetAccountingHeadRoleForUpdateDto>()
                {
                    IsSuccess = true,
                    Message = "The record found",
                    Data = resultGetAccountingHeadRole
                };
            }
            else
            {
                return new ResultDto<ResultGetAccountingHeadRoleForUpdateDto>()
                {
                    IsSuccess = false,
                    Message = "The record was not found",
                    Data = new ResultGetAccountingHeadRoleForUpdateDto()
                };
            }
        }
        catch (Exception e)
        {
            return new ResultDto<ResultGetAccountingHeadRoleForUpdateDto>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new ResultGetAccountingHeadRoleForUpdateDto()
            };
        }

    }
}