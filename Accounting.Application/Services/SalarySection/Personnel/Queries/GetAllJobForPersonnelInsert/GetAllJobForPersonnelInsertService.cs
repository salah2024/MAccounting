using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllJobForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllJobForPersonnelInsert;
public class GetAllJobForPersonnelInsertService: IGetAllJobForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllJobForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllJobForPersonnelInsertDto>> GetAllJobForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllJobForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllJobForPersonnelInsertDto> lstGetAllJob = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "job")
                .Select(bi => new ResultGetAllJobForPersonnelInsertDto()
                {
                    JobId = bi.ID,
                    JobName = bi.Name
                }).ToList();
            if (lstGetAllJob.Any())
            {
                result.IsSuccess = true;
                result.Message = "success";
                result.Data = lstGetAllJob;
                result.ListCount = lstGetAllJob.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllJobForPersonnelInsertDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "ex";
            result.Data = new List<ResultGetAllJobForPersonnelInsertDto>();
        }
        return result;
    }
}
