using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorMediaWithId;

public interface IGetVisitorMediaWithIdService
{
    ResultDto<ResultVisitorMediaWithIdDto> GetVisitorMediaWithId(RequestVisitorMediaWithIdDto Request);
}