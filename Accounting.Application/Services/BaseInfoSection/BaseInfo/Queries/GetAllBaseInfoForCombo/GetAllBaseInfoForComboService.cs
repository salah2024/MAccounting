using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoForCombo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoForCombo;

public class GetAllBaseInfoForComboService: IGetAllBaseInfoForComboService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllBaseInfoForComboService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBaseInfoForComboDto>> GetAllBaseInfoForCombo(RequestGetAllBaseInfoForComboDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        int rowsCount = 0;
        var LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var qryAllBaseInfoForCombo = _context.BaseInfos.Where(x => x.BaseInfoTypeId == Request.BaseInfoTypeId)
            .Select(p => new ResultGetAllBaseInfoForComboDto()
            {
                Name = p.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                    p.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId).Name : p.Name,
                BaseInfoId = p.ID,
                Order = p.Order,
            }).OrderBy(x => x.Order).AsQueryable();
        List<ResultGetAllBaseInfoForComboDto> lstAllBaseInfoes = new List<ResultGetAllBaseInfoForComboDto>();
        lstAllBaseInfoes = qryAllBaseInfoForCombo.ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllBaseInfoForComboDto>>()
        {
            Data = lstAllBaseInfoes,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}