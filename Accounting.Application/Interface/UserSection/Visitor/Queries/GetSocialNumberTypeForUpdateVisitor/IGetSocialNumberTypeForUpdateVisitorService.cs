using Accounting.Application.Services.UserSection.Visitor.Queries.GetSocialNumberTypeForUpdateVisitor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetSocialNumberTypeForUpdateVisitor;

public interface IGetSocialNumberTypeForUpdateVisitorService
{
    ResultDto<List<ResultGetSocialNumberTypeForUpdateVisitorDto>> GetSocialNumberTypeForUpdateVisitor();
}