using Accounting.Application.Services.UserSection.Visitor.Queries.GetRegisterByVisitor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetRegisterByVisitor;

public interface IGetRegisterByVisitorService
{
    ResultDto<List<ResultGetRegisterByVisitorDto>> GetRegisterByVisitor(RequestGetRegisterByVisitorDto request);
}