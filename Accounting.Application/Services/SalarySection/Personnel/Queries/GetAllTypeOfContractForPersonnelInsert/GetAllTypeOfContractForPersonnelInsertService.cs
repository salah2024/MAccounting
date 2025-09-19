using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfContractForPersonnelInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfContractForPersonnelInsert;
public class GetAllTypeOfContractForPersonnelInsertService: IGetAllTypeOfContractForPersonnelInsertService
{
    private IDataBaseContext _context;

    public GetAllTypeOfContractForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllTypeOfContractForPersonnelInsertDto>> GetAllTypeOfContractForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllTypeOfContractForPersonnelInsertDto>>();
        try
        {
            List<ResultGetAllTypeOfContractForPersonnelInsertDto> lstGetAllTypeOfContract = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "TypeOfContract")
                .Select(bi => new ResultGetAllTypeOfContractForPersonnelInsertDto()
                {
                    TypeOfContractId = bi.ID,
                    TypeOfContractName = bi.Name
                }).ToList();
            if (lstGetAllTypeOfContract.Any())
            {
                result.IsSuccess = true;
                result.Message = "";
                result.Data = lstGetAllTypeOfContract;
                result.ListCount = lstGetAllTypeOfContract.Count;
            }
            else
            {
                result.Message = "no record";
                result.Data = new List<ResultGetAllTypeOfContractForPersonnelInsertDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "ex";
            result.Data = new List<ResultGetAllTypeOfContractForPersonnelInsertDto>();
        }
        return result;
    }
}
