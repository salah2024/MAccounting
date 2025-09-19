using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfInsuranceForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfInsuranceForPersonnelInsert;
public class GetAllTypeOfInsuranceForPersonnelInsertService: IGetAllTypeOfInsuranceForPersonnelInsertService
{
    IDataBaseContext _context;

    public GetAllTypeOfInsuranceForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllTypeOfInsuranceForPersonnelInsertDto>> GetAllTypeOfInsuranceForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllTypeOfInsuranceForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllTypeOfInsuranceForPersonnelInsertDto> lstGetAllTypeOfInsurance = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "typeofinsurance")
                .Select(bi => new ResultGetAllTypeOfInsuranceForPersonnelInsertDto()
                {
                    TypeOfInsuranceId = bi.ID,
                    TypeOfInsuranceName = bi.Name
                }).ToList();
            if (lstGetAllTypeOfInsurance.Any())
            {
                result.IsSuccess = true;
                result.Message = "success";
                result.Data = lstGetAllTypeOfInsurance;
                result.ListCount = lstGetAllTypeOfInsurance.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllTypeOfInsuranceForPersonnelInsertDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "ex";
            result.Data = new List<ResultGetAllTypeOfInsuranceForPersonnelInsertDto>();
        }
        return result;
    }
}
