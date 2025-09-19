using Accounting.Application.Interface.UserSection.Visitor.Queries.GetRegisterByVisitor;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetRegisterByVisitor;

public  class GetRegisterByVisitorService: IGetRegisterByVisitorService
{
    private readonly IDataBaseContext _context;

    public GetRegisterByVisitorService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetRegisterByVisitorDto>> GetRegisterByVisitor(RequestGetRegisterByVisitorDto request)
    {
        var result = _context.Users
            .Where(u => u.CreatorId == request.VisitorId)
            .Select(item => new ResultGetRegisterByVisitorDto()
            {
                FullName = item.FirstName,
                CustomerId = item.Id
            }).ToList();

        return new ResultDto<List<ResultGetRegisterByVisitorDto>>()
        {
            Data = result,
                
        };
    }
}