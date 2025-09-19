using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoTypeForCombo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoTypeForCombo;

public class GetAllBaseInfoTypeForComboService : IGetAllBaseInfoTypeForComboService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetAllBaseInfoTypeForComboService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto<List<ResultGetAllBaseInfoTypeForComboDto>> GetAllBaseInfoTypeForCombo()
    {
        int rowsCount = 0;
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken(); //Guid.Parse(LangId);
        var qryAllBaseInfoType = _context.BaseInfoTypes.Select(p => new ResultGetAllBaseInfoTypeForComboDto()
        {
            BaseName = p.Name,
            Name = p.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                p.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.Name,
            BaseInfoTypeId = p.ID
        }).AsQueryable();
        List<ResultGetAllBaseInfoTypeForComboDto> lstAllBaseInfoTypees = new List<ResultGetAllBaseInfoTypeForComboDto>();
        lstAllBaseInfoTypees = qryAllBaseInfoType.ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllBaseInfoTypeForComboDto>>()
        {
            Data = lstAllBaseInfoTypees,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}