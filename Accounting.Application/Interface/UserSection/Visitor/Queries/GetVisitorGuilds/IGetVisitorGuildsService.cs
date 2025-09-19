using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorGuilds;

public interface IGetVisitorGuildsService
{
    ResultDto<List<ResultVisitorGuildsDto>> GetVisitorGuilds(RequestVisitorGuildsDto Request);
}