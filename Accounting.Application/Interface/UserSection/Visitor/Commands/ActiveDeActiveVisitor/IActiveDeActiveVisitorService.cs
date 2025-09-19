using Accounting.Application.Services.UserSection.Visitor.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.ActiveDeActiveVisitor;

public interface IActiveDeActiveVisitorService
{
    ResultDto ActiveDeActiveVisitor(ActiveDeActiveVisitorFrm request);
}