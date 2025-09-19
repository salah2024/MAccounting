using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllOrganizationLevelForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllOrganizationLevelForPersonnelInsert;
public class GetAllOrganizationLevelForPersonnelInsertService: IGetAllOrganizationLevelForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllOrganizationLevelForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllOrganizationLevelForPersonnelInsertDto>> GetAllOrganizationLevelForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllOrganizationLevelForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllOrganizationLevelForPersonnelInsertDto> lstGetAllOrganizationLevel = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "OrganizationLevel")
                .Select(bi => new ResultGetAllOrganizationLevelForPersonnelInsertDto()
                {
                    OrganizationLevelId = bi.ID,
                    OrganizationLevelName = bi.Name,
                }).ToList();
            if (lstGetAllOrganizationLevel.Any())
            {
                result.IsSuccess = true;
                result.Message = "";
                result.Data = lstGetAllOrganizationLevel;
                result.ListCount = lstGetAllOrganizationLevel.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllOrganizationLevelForPersonnelInsertDto>();
            }

        }
        catch (Exception ex)
        {
            result.Message = "";
            result.Data = new List<ResultGetAllOrganizationLevelForPersonnelInsertDto>();
        }
        return result;  
    }
}
