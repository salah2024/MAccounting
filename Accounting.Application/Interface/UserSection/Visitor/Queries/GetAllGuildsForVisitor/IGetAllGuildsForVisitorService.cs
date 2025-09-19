using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllGuildsForVisitor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllGuildsForVisitor;

public interface IGetAllGuildsForVisitorService
{
    ResultDto<List<ResultAllGuildsForVisitorDto>> GetAllGuildsForVisitor();
}