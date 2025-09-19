using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllLanguageForPersonnelInsert;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllLanguageForPersonnelInsert;
public class GetAllLanguageForPersonnelInsertService: IGetAllLanguageForPersonnelInsertService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageForPersonnelInsertDto>> GetAllLanguageForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllLanguageForPersonnelInsertDto>>();
        try
        {
            
            List<ResultGetAllLanguageForPersonnelInsertDto> lstResultGetAllLanguage = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "language").Select(bi =>
                    new ResultGetAllLanguageForPersonnelInsertDto()
                    {
                        LanguageId = bi.ID,
                        LanguageName = bi.Description
                    }).ToList();

            if (lstResultGetAllLanguage.Count > 0)
            {
                result.IsSuccess = true;
                result.Message = "";
                result.Data = lstResultGetAllLanguage;
                result.ListCount = lstResultGetAllLanguage.Count;
            }
            else
            {
           
                result.Message = "";
                result.Data = new List<ResultGetAllLanguageForPersonnelInsertDto>();

            }
        }
        catch (Exception e)
        {
            result.Message = "";
            result.Data = new List<ResultGetAllLanguageForPersonnelInsertDto>();
        }
        return result;
    }
}
