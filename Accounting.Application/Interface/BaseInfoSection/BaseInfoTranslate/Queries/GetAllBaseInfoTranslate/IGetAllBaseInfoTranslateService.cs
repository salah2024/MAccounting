using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetAllBaseInfoTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Queries.GetAllBaseInfoTranslate;

public interface IGetAllBaseInfoTranslateService
{
    ResultDto<List<ResultGetAllBaseInfoTranslateDto>> GetAllBaseInfoTranslate(RequestGetAllBaseInfoTranslateDto Request);
}