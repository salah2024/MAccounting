using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorMedia;

public interface IInsertVisitorMediaService
{
    ResultDto InsertVisitorMedia(NewVisitorMediaFrm request);
}