using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfTaxExemptionForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfTaxExemptionForPersonnelInsert;
public class GetAllTypeOfTaxExemptionForPersonnelInsertService: IGetAllTypeOfTaxExemptionForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllTypeOfTaxExemptionForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;     
    }
    public ResultDto<List<ResultGetAllTypeOfTaxExemptionForPersonnelInsertDto>> GetAllTypeOfTaxExemptionForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllTypeOfTaxExemptionForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllTypeOfTaxExemptionForPersonnelInsertDto> lstGetAllTypeOfTaxExemption = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "typeoftaxexemption")
                .Select(bi => new ResultGetAllTypeOfTaxExemptionForPersonnelInsertDto()
                {
                    TypeOfTaxExemptionId = bi.ID,
                    TypeOfTaxExemptionName = bi.Name
                }).ToList();
            if (lstGetAllTypeOfTaxExemption.Any())
            {
                result.IsSuccess = true;
                result.Message = "success";
                result.Data = lstGetAllTypeOfTaxExemption;
                result.ListCount = lstGetAllTypeOfTaxExemption.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllTypeOfTaxExemptionForPersonnelInsertDto>();
            }

        }
        catch (Exception e)
        {
            result.Message = "ex";
            result.Data = new List<ResultGetAllTypeOfTaxExemptionForPersonnelInsertDto>();
        }
        return result;

    }
}
