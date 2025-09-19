using Accounting.Application.Services.UserSection.User.Commands.InsertUserMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.InsertUserMedia;

public interface IInsertUserMediaService
{
    ResultDto InsertUserMedia(NewUserMediaFrm request);
}