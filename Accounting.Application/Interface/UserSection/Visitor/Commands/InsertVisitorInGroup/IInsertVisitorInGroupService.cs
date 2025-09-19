using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorInGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorInGroup;

public interface IInsertVisitorInGroupService
{
    ResultDto InsertVisitorInGroup(RequestInsertVisitorInGroupDto Request);
}