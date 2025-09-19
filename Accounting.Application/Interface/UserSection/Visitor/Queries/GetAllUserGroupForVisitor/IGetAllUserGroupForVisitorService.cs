using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;

public interface IGetAllUserGroupForVisitorService
{
    ResultDto<List<ResultGetAllUserGroupForVisitorDto>> GetAllUserGroupForVisitor();
}