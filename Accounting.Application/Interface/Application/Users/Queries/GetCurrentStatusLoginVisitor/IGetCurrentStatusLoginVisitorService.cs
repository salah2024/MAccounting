using Accounting.Application.Services.Application.Users.Queries.GetCurrentStatusLoginVisitor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Users.Queries.GetCurrentStatusLoginVisitor;

public interface IGetCurrentStatusLoginVisitorService
{
    ResultDto<ResultGetCurrentStatusLoginVisitorDto> GetCurrentStatusLoginVisitor(
        RequestGetCurrentStatusLoginVisitorDto request);
}