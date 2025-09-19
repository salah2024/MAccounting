using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfEmploymentsForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfEmploymentsForPersonnelInsert;
public class GetAllTypeOfEmploymentsForPersonnelInsertService: IGetAllTypeOfEmploymentsForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllTypeOfEmploymentsForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllTypeOfEmploymentsForPersonnelInsertDto>> GetAllTypeOfEmploymentsForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllTypeOfEmploymentsForPersonnelInsertDto>>();

        try
        {
            List<ResultGetAllTypeOfEmploymentsForPersonnelInsertDto> lstGetAllTypeOfEmployments = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "typeofemployment")
                .Select(bi => new ResultGetAllTypeOfEmploymentsForPersonnelInsertDto()
                {
                    TypeOfEmploymentsId = bi.ID,
                    TypeOfEmploymentsName = bi.Name
                }).ToList();
            if(lstGetAllTypeOfEmployments.Any())
            {
                result.IsSuccess = true;
                result.Message = "success";
                result.Data = lstGetAllTypeOfEmployments;
                result.ListCount = lstGetAllTypeOfEmployments.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllTypeOfEmploymentsForPersonnelInsertDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "ex";
            result.Data = new List<ResultGetAllTypeOfEmploymentsForPersonnelInsertDto>();
        }
        return result;
    }
}
