using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetBaseInfoWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetBaseInfoWithId;

public class GetBaseInfoWithIdService: IGetBaseInfoWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetBaseInfoWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultBaseInfoDto> GetBaseInfoWithId(RequestBaseInfoDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var qryBaseInfo = _context.BaseInfos.Where(x => x.ID == Request.BaseInfoId)
            .Select(x => new ResultBaseInfoDto()
            {
                Name = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                Description = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description : x.Description,
                BaseInfoTypeId = x.BaseInfoTypeId,
            }).AsQueryable();
        if (qryBaseInfo.Count() != 0)
        {
            string strMessage = "The record found";
            ResultBaseInfoDto ResultBaseInfo = qryBaseInfo.FirstOrDefault();
            return new ResultDto<ResultBaseInfoDto>()
            {
                Data = ResultBaseInfo,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto<ResultBaseInfoDto>()
            {
                Data = new ResultBaseInfoDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}