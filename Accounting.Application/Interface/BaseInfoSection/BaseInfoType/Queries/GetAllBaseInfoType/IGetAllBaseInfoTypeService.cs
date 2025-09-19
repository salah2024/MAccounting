using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;

public interface IGetAllBaseInfoTypeService
{
    ResultDto<List<ResultGetAllBaseInfoTypeDto>> GetAllBaseInfoType(RequestGetAllBaseInfoTypeDto Request, string LangId);
}