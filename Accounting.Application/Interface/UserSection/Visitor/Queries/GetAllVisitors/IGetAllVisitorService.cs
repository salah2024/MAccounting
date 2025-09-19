using Accounting.Application.Services.VisitorSection.Visitor.Queries.GetAllVisitors;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitor;

public interface IGetAllVisitorService
{
    ResultDto<List<ResultAllVisitorsDto>> GetAllVisitor(RequestGetAllVisitorsDto Request);
}