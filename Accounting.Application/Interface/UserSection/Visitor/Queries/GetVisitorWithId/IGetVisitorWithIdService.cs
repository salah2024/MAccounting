using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorWithId;

public interface IGetVisitorWithIdService
{
    ResultDto<ResultGetVisitorWithIdDto> GetVisitorWithId(RequestGetVisitorWithIdDto Request);
}