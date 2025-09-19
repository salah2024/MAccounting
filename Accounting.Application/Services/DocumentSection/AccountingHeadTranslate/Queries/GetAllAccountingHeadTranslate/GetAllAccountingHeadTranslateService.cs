using Accounting.Application.Interface.AccountingHeadSection.AccountingHeadTranslate.Queries.GetAllAccountingHeadTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadTranslate.Queries.GetAllAccountingHeadTranslate;

public class GetAllAccountingHeadTranslateService: IGetAllAccountingHeadTranslateService
{
    private IDataBaseContext _context;

    public GetAllAccountingHeadTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllAccountingHeadTranslateDto>> GetAllAccountingHeadTranslate(RequestGetAllAccountingHeadTranslateDto Request)
    {
        List<ResultGetAllAccountingHeadTranslateDto> lstPMT =
            _context.AccountingHeadTranslates.Where(x => x.AccountingHeadId == Request.AccountingHeadId)
                .Select(PMT => new ResultGetAllAccountingHeadTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName = PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllAccountingHeadTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}
