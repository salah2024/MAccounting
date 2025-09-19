using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfInfoForPersonnelInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfInfoForPersonnelInsert;
public class GetAllTypeOfInfoForPersonnelInsertService: IGetAllTypeOfInfoForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllTypeOfInfoForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllTypeOfInfoForPersonnelInsertDto>> GetAllTypeOfInfoForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllTypeOfInfoForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllTypeOfInfoForPersonnelInsertDto> lstGetAllTypeInfo = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "typeofinfo")
                .Select(bi => new ResultGetAllTypeOfInfoForPersonnelInsertDto()
                {
                    TypeOfInfoId = bi.ID,
                    TypeOfInfoName = bi.Name
                }).ToList();
            if (lstGetAllTypeInfo.Any())
            {
                result.IsSuccess = true;
                result.Message = "success";
                result.Data = lstGetAllTypeInfo;
                result.ListCount = lstGetAllTypeInfo.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllTypeOfInfoForPersonnelInsertDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "no record";
            result.Data = new List<ResultGetAllTypeOfInfoForPersonnelInsertDto>();
        }
        return result;
    }
}
