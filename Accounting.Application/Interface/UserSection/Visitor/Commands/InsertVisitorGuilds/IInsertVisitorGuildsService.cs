using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorGuilds;

public interface IInsertVisitorGuildsService
{
    ResultDto InsertVisitorGuild(RequestVisitorGuildListForInsertDto Request);
}