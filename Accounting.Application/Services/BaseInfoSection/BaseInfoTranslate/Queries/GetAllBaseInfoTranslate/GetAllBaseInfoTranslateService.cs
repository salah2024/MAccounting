using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Queries.GetAllBaseInfoTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetAllBaseInfoTranslate;

public class GetAllBaseInfoTranslateService : IGetAllBaseInfoTranslateService
{
    private IDataBaseContext _context;

    public GetAllBaseInfoTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllBaseInfoTranslateDto>> GetAllBaseInfoTranslate(RequestGetAllBaseInfoTranslateDto Request)
    {
        List<ResultGetAllBaseInfoTranslateDto> lstPMT =
            _context.BaseInfoTranslates.Where(x => x.BaseInfoId == Request.BaseInfoId)
                .Select(PMT => new ResultGetAllBaseInfoTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllBaseInfoTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}