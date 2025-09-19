using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllEducationForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllEducationForPersonnelInsert;
public class GetAllEducationForPersonnelInsertService: IGetAllEducationForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllEducationForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllEducationForPersonnelInsertDto>> GetAllEducationForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllEducationForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllEducationForPersonnelInsertDto> lstGetAllEducation = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "education")
                .Select(bi => new ResultGetAllEducationForPersonnelInsertDto()
                {
                    EducationId = bi.ID,
                    EducationName = bi.Name,
                }).ToList();
            if (lstGetAllEducation.Count > 0)
            {
                result.IsSuccess = true;
                result.Message = "";
                result.Data = lstGetAllEducation;
                result.ListCount = lstGetAllEducation.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllEducationForPersonnelInsertDto>();

            }
        }
        catch (Exception e)
        {
            result.Message = "ex";
            result.Data = new List<ResultGetAllEducationForPersonnelInsertDto>();
        }
        return result;
    }
}
