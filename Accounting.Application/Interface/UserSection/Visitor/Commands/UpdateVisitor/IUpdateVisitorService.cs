using Accounting.Application.Services.UserSection.Visitor.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.UpdateVisitor;

public interface IUpdateVisitorService
{
    ResultDto UpdateVisitor(VisitorUpdateFrm request);
}