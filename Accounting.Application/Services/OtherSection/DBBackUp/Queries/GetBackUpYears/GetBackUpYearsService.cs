using Accounting.Application.Interface.OtherSection.DBBackUp.Queries.GetBackUpYears;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.OtherSection.DBBackUp.Queries.GetBackUpYears;

public class GetBackUpYearsService: IGetBackUpYearsService
{
    private readonly IDataBaseContext _context;
    public GetBackUpYearsService(IDataBaseContext context)
    {
        _context=context;
    }
    public ResultDto<List<BackUpYearsDto>> GetBackUpYears()
    {
            List<BackUpYearsDto> lstYears = _context.BackUpHistories.Select(x => new BackUpYearsDto
            {
                Year = x.Year
            }).DistinctBy(p => p.Year).ToList();

            return new ResultDto<List<BackUpYearsDto>>()
            {
                Data = lstYears,
                IsSuccess = true,
                Message = "The list was returned correctly"
            };
       
    }
}