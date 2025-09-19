using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoWithBaseInfoTypeName;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoWithBaseInfoTypeName;

public class GetAllBaseInfoWithBaseInfoTypeNameService: IGetAllBaseInfoWithBaseInfoTypeNameService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllBaseInfoWithBaseInfoTypeNameService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBaseInfoWithBaseInfoTypeNameDto>> 
        GetAllBaseInfoWithBaseInfoTypeName(RequestGetAllBaseInfoWithBaseInfoTypeNameDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        int rowsCount = 0;
        Guid LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var qryAllBaseInfoWithBaseInfoTypeName = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == Request.BaseInfoTypeName.ToLower())
            .Select(p => new ResultGetAllBaseInfoWithBaseInfoTypeNameDto()
            {
                Name = p.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    p.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.Name,
                BaseInfoId = p.ID,
                Order = p.Order
            }).OrderBy(x => x.Order).AsQueryable();
        List<ResultGetAllBaseInfoWithBaseInfoTypeNameDto> lstAllBaseInfoes = new List<ResultGetAllBaseInfoWithBaseInfoTypeNameDto>();
        lstAllBaseInfoes = qryAllBaseInfoWithBaseInfoTypeName.ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllBaseInfoWithBaseInfoTypeNameDto>>()
        {
            Data = lstAllBaseInfoes,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}