using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllBaseInfoTypeTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllBaseInfoTypeTranslate;

public class GetAllBaseInfoTypeTranslateService : IGetAllBaseInfoTypeTranslateService
{
    private IDataBaseContext _context;

    public GetAllBaseInfoTypeTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllBaseInfoTypeTranslateDto>> GetAllBaseInfoTypeTranslate(RequestGetAllBaseInfoTypeTranslateDto Request)
    {
        List<ResultGetAllBaseInfoTypeTranslateDto> lstPMT =
            _context.BaseInfoTypeTranslates.Where(x => x.BaseInfoTypeId == Request.BaseInfoTypeId)
                .Select(PMT => new ResultGetAllBaseInfoTypeTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllBaseInfoTypeTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}