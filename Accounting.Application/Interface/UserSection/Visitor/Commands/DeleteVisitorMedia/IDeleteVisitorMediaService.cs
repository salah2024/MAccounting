using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteVisitorMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteVisitorMedia;

public interface IDeleteVisitorMediaService
{
    ResultDto DeleteVisitorMedia(RequestDeleteVisitorMediaDto request);
}