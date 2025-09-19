using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteVisitor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteVisitor;

public interface IDeleteVisitorService
{
    Task<ResultDto> DeleteVisitor(RequestDeleteVisitorDto Request);
}