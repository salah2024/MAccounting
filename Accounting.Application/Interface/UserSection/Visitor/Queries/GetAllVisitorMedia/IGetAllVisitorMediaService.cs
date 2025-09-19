using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitorMedia;

public interface IGetAllVisitorMediaService
{
    ResultDto<List<ResultGetAllVisitorMediaDto>> GetAllVisitorMedia(RequestGetAllVisitorMediaDto request);
}