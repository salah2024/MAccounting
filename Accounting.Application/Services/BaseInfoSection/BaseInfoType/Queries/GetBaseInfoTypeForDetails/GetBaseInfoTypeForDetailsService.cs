using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeForDetails;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeForDetails;

public class GetBaseInfoTypeForDetailsService: IGetBaseInfoTypeForDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetBaseInfoTypeForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultBaseInfoTypeForDetailsDto> GetBaseInfoTypeForDetails(RequestBaseInfoTypeForDetailsDto Request,string LangId)
    {
        Guid LanguageId = Guid.Parse(LangId);
        var qryBaseInfoType = _context.BaseInfoTypes.Where(x => x.ID == Request.BaseInfoTypeId)
            .Select(x => new ResultBaseInfoTypeForDetailsDto()
            {
                Name = x.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                Description = x.Description,
            }).AsQueryable();
        if (qryBaseInfoType.Count() != 0)
        {
            string strMessage = "The record found";
            ResultBaseInfoTypeForDetailsDto ResultBaseInfoType = qryBaseInfoType.FirstOrDefault();
            return new ResultDto<ResultBaseInfoTypeForDetailsDto>()
            {
                Data = ResultBaseInfoType,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record not found";
            return new ResultDto<ResultBaseInfoTypeForDetailsDto>()
            {
                Data = new ResultBaseInfoTypeForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}