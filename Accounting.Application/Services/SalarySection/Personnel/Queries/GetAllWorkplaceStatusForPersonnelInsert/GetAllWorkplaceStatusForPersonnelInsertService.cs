using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllWorkplaceStatusForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllWorkplaceStatusForPersonnelInsert;
public class GetAllWorkplaceStatusForPersonnelInsertService: IGetAllWorkplaceStatusForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllWorkplaceStatusForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllWorkplaceStatusForPersonnelInsertDto>> GetAllWorkplaceStatusForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllWorkplaceStatusForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllWorkplaceStatusForPersonnelInsertDto> lstGetAllWorkplaceStatus = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "WorkplaceStatus")
                .Select(bi => new ResultGetAllWorkplaceStatusForPersonnelInsertDto()
                {
                    WorkplaceStatusId = bi.ID,
                    WorkplaceStatusName = bi.Name,
                }).ToList();
            if (lstGetAllWorkplaceStatus.Any())
            {
                result.IsSuccess = true;
                result.Message = "success";
                result.Data = lstGetAllWorkplaceStatus;
                result.ListCount = lstGetAllWorkplaceStatus.Count;
            }
            else
            {
                result.Message = "norecord";
                result.Data = new List<ResultGetAllWorkplaceStatusForPersonnelInsertDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "ex";
            result.Data = new List<ResultGetAllWorkplaceStatusForPersonnelInsertDto>();
        }
        return result;
    }
}
