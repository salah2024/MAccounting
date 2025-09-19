using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllCountryForPersonnelInsert;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;

namespace Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllCountryForPersonnelInsert;
public class GetAllCountryForPersonnelInsertService: IGetAllCountryForPersonnelInsertService
{
    private readonly IDataBaseContext _context;

    public GetAllCountryForPersonnelInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllCountryForPersonnelInsertDto>> GetAllCountryForPersonnelInsert()
    {
        var result = new ResultDto<List<ResultGetAllCountryForPersonnelInsertDto>>();

        try
        {
            var getAllCountries = _context.ProvinceCities.Where(p => p.ParentId == null).Select(pc =>
                new ResultGetAllCountryForPersonnelInsertDto()
                {
                    CountryId = pc.ID,
                    Name = pc.Name,
                    Priority = pc.Priority
                }).OrderBy(o => o.Priority).ToList();

            if (getAllCountries.Count > 0)
            {
                result.IsSuccess = true;
                result.Message = "";
                result.Data = getAllCountries;
                result.ListCount = getAllCountries.Count;
            }
            else
            {
                result.Message = "";
                result.Data = new List<ResultGetAllCountryForPersonnelInsertDto>();
               
            }
        }
        catch (Exception ex)
        {
            result.Message = "";
            result.Data = new List<ResultGetAllCountryForPersonnelInsertDto>();
            
        }
        return result;
    }
}
