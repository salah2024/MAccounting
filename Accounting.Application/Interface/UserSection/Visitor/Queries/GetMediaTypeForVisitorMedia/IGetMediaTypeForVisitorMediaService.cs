using Accounting.Application.Services.UserSection.Visitor.Queries.GetMediaTypeForVisitorMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetMediaTypeForVisitorMedia;

public interface IGetMediaTypeForVisitorMediaService
{
    ResultDto<List<ResultMediaTypeForVisitorMediaDto>> GetMediaTypeForVisitorMedia();
}