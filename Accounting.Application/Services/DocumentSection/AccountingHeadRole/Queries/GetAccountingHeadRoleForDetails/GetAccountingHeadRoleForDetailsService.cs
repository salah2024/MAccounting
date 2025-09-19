using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForDetails;

public class GetAccountingHeadRoleForDetailsService: IGetAccountingHeadRoleForDetailsService
{
    private readonly IDataBaseContext _context;

    public GetAccountingHeadRoleForDetailsService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAccountingHeadRoleForDetailsDto> GetAccountingHeadRoleForDetails(RequestGetAccountingHeadRoleForDetailsDto request)
    {
        try
        {
            var qurAccountingHeadRole = _context.AccountingHeadRoles.Where(a => a.ID == request.AccountingHeadRoleId)
                .Select(x => new ResultGetAccountingHeadRoleForDetailsDto()
                {
                    AccountingHeadId = x.AccountingHeadId,
                    RoleId = x.RoleId
                }).AsQueryable();
            if (qurAccountingHeadRole.Count() != 0)
            {
                ResultGetAccountingHeadRoleForDetailsDto resultGetAccountingHeadRole =
                    qurAccountingHeadRole.FirstOrDefault();
                return new ResultDto<ResultGetAccountingHeadRoleForDetailsDto>()
                {
                    IsSuccess = true,
                    Message = "The record found",
                    Data = resultGetAccountingHeadRole
                };
            }
            else
            {
                return new ResultDto<ResultGetAccountingHeadRoleForDetailsDto>()
                {
                    IsSuccess = false,
                    Message = "The record was not found",
                    Data = new ResultGetAccountingHeadRoleForDetailsDto()
                };
            }
        }
        catch (Exception e)
        {
            return new ResultDto<ResultGetAccountingHeadRoleForDetailsDto>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new ResultGetAccountingHeadRoleForDetailsDto()
            };
        }
    }
}