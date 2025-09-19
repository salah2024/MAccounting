using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetBaseInfoForDetails;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetBaseInfoForDetails;

public class GetBaseInfoForDetailsService : IGetBaseInfoForDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetBaseInfoForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultBaseInfoForDetailsDto> GetBaseInfoForDetails(RequestBaseInfoForDetailsDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var qryBaseInfo = _context.BaseInfos.Where(x => x.ID == Request.BaseInfoId)
            .Select(x => new ResultBaseInfoForDetailsDto()
            {
                Name = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                Description = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description : x.Description,
                BaseInfoTypeName = x.BaseInfoType.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.BaseInfoType.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
            }).AsQueryable();
        if (qryBaseInfo.Count() != 0)
        {
            ResultBaseInfoForDetailsDto ResultBaseInfo = qryBaseInfo.FirstOrDefault();
            string strMessage = "The record found";
            return new ResultDto<ResultBaseInfoForDetailsDto>()
            {
                Data = ResultBaseInfo,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto<ResultBaseInfoForDetailsDto>()
            {
                Data = new ResultBaseInfoForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}