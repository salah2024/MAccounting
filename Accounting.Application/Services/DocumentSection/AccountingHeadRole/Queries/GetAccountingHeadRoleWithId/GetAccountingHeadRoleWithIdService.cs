using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleWithId;

public class GetAccountingHeadRoleWithIdService: IGetAccountingHeadRoleWithIdService
{
    private readonly IDataBaseContext _context;

    public GetAccountingHeadRoleWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAccountingHeadRoleWithIdDto> GetAccountingHeadRoleWithId(RequestGetAccountingHeadRoleWithIdDto request)
    {
        try
        {
            var qurAccountingHeadRole = _context.AccountingHeadRoles.Where(a => a.ID == request.AccountingHeadRoleId)
                .Select(x => new ResultGetAccountingHeadRoleWithIdDto()
                {
                    AccountingHeadId = x.AccountingHeadId,
                    RoleId = x.RoleId
                }).AsQueryable();
            if (qurAccountingHeadRole.Count() != 0)
            {
                ResultGetAccountingHeadRoleWithIdDto resultGetAccountingHeadRole = qurAccountingHeadRole.FirstOrDefault();
                return new ResultDto<ResultGetAccountingHeadRoleWithIdDto>()
                {
                    IsSuccess = true,
                    Message = "The record found",
                    Data = resultGetAccountingHeadRole
                };
            }
            else
            {
                return new ResultDto<ResultGetAccountingHeadRoleWithIdDto>()
                {
                    IsSuccess = false,
                    Message = "The record was not found",
                    Data = new ResultGetAccountingHeadRoleWithIdDto()
                };
            }
        }
        catch (Exception e)
        {
            return new ResultDto<ResultGetAccountingHeadRoleWithIdDto>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new ResultGetAccountingHeadRoleWithIdDto()
            };
        }
    }
}