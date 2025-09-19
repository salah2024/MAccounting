using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAllAccountingHeadRole;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAllAccountingHeadRole;

public class GetAllAccountingHeadRoleService: IGetAllAccountingHeadRoleService
{
    private readonly IDataBaseContext _context;

    public GetAllAccountingHeadRoleService(IDataBaseContext context)
    {
        _context = context; 
    }
    public ResultDto<List<ResultGetAllAccountingHeadRoleDto>> GetAllAccountingHeadRole(RequestGetAllAccountingHeadRoleDto request)
    {
            
        try
        {
            int rowsCount = 0;
            var result = _context.AccountingHeadRoles.Where(a => a.IsDeleted == false).Select(x =>
                new ResultGetAllAccountingHeadRoleDto()
                {
                    AccountingHeadId = x.AccountingHeadId,
                    RoleId = x.RoleId
                }).AsQueryable();
            if (result.Count()>0)
            {
                List<ResultGetAllAccountingHeadRoleDto> resultGetAllAccountingHeadRole =
                    result.ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
                return new ResultDto<List<ResultGetAllAccountingHeadRoleDto>>()
                {
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    Data = resultGetAllAccountingHeadRole
                };
            }
            else
            {
                return new ResultDto<List<ResultGetAllAccountingHeadRoleDto>>()
                {
                    IsSuccess = true,
                    Message = "No record found",
                    Data = new List<ResultGetAllAccountingHeadRoleDto>()
                };
            }

        }
        catch (Exception e)
        {
            return new ResultDto<List<ResultGetAllAccountingHeadRoleDto>>()
            {
                IsSuccess = true,
                Message = "Error In System",
                Data = new List<ResultGetAllAccountingHeadRoleDto>()
            };
        }
    }
}