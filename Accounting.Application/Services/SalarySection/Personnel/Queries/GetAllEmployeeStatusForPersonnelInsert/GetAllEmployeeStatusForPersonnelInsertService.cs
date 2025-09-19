using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllEmployeeStatusForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllEmployeeStatusForPersonnelInsert;
public class GetAllEmployeeStatusForPersonnelInsertService: IGetAllEmployeeStatusForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllEmployeeStatusForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllEmployeeStatusForPersonnelInsertDto>> GetAllEmployeeStatusForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllEmployeeStatusForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllEmployeeStatusForPersonnelInsertDto> lstGetAllEmployeeStatus = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "EmployeeStatus")
                .Select(bi => new ResultGetAllEmployeeStatusForPersonnelInsertDto()
                {
                    EmployeeStatusId = bi.ID,
                    EmployeeStatusName = bi.Name
                }).ToList();
            if (lstGetAllEmployeeStatus.Any())
            {
                result.IsSuccess = true;
                result.Message = "";
                result.Data =lstGetAllEmployeeStatus;
                result.ListCount = lstGetAllEmployeeStatus.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllEmployeeStatusForPersonnelInsertDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "ex";
            result.Data = new List<ResultGetAllEmployeeStatusForPersonnelInsertDto>();
        }
        return result;
    }
}
