using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorGroups;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorGroups;

public interface IGetVisitorGroupsService
{
    ResultDto<List<ResultVisitorGroupsDto>> GetVisitorGroups(RequestVisitorGroupsDto Request);
}