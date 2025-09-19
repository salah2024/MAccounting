using Accounting.Application.Services.UserSection.User.Queries.GetMediaTypeForUserMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetMediaTypeForUserMedia;

public interface IGetMediaTypeForUserMediaService
{
    ResultDto<List<ResultMediaTypeForUserMediaDto>> GetMediaTypeForUserMedia();
}