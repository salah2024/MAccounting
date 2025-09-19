using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllOrganizationalPositionForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllOrganizationalPositionForPersonnelInsert;
public class GetAllOrganizationalPositionForPersonnelInsertService: IGetAllOrganizationalPositionForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllOrganizationalPositionForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllOrganizationalPositionForPersonnelInsertDto>> GetAllOrganizationalPositionForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllOrganizationalPositionForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllOrganizationalPositionForPersonnelInsertDto> lstGetAllOrganizationalPosition = _context
                .BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "OrganizationalPosition").Select(x =>
                    new ResultGetAllOrganizationalPositionForPersonnelInsertDto()
                    {
                        OrganizationalPositionId = x.ID,
                        OrganizationalPositionName = x.Name

                    }).ToList();
            if (lstGetAllOrganizationalPosition.Any())
            {
                result.IsSuccess = true;
                result.Message = "";
                result.Data = lstGetAllOrganizationalPosition;
                result.ListCount = lstGetAllOrganizationalPosition.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllOrganizationalPositionForPersonnelInsertDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "";
            result.Data = new List<ResultGetAllOrganizationalPositionForPersonnelInsertDto>();
        }
        return result;
    }
}
