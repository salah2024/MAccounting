using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoWithBaseInfoTypeName;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoWithBaseInfoTypeName;

public interface IGetAllBaseInfoWithBaseInfoTypeNameService
{
    ResultDto<List<ResultGetAllBaseInfoWithBaseInfoTypeNameDto>> 
        GetAllBaseInfoWithBaseInfoTypeName(RequestGetAllBaseInfoWithBaseInfoTypeNameDto Request, ResultGetTokenDto resultGetTokenDto);
}