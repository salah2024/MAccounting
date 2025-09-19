using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Application.Interface.Application.Users.Queries.GetCurrentStatusLoginVisitor;

namespace Accounting.Application.Services.Application.Users.Queries.GetCurrentStatusLoginVisitor;

public class GetCurrentStatusLoginVisitorService : IGetCurrentStatusLoginVisitorService
{
    private readonly IDataBaseContext _context;

    public GetCurrentStatusLoginVisitorService(IDataBaseContext context)
    {
            _context = context;
        }
    public ResultDto<ResultGetCurrentStatusLoginVisitorDto> GetCurrentStatusLoginVisitor(RequestGetCurrentStatusLoginVisitorDto request)
    {
            var result = new ResultDto<ResultGetCurrentStatusLoginVisitorDto>();
            try
            {
                var getCurrentStatusLogin = _context.Users.FirstOrDefault(u => u.Id == request.VisitorId);
                result.IsSuccess = true;
                result.Message = "success";
                result.Data = new ResultGetCurrentStatusLoginVisitorDto()
                {
                    CurrentStatusLogin = getCurrentStatusLogin.IsLoginApp
                };

            }
            catch (Exception e)
            {
                result.Message = "error ex";
                result.Data = new ResultGetCurrentStatusLoginVisitorDto();
            }
            return result;
        }
}