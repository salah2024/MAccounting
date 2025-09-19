using Accounting.Application.Interface.DistributeSection.VisitorBasePlan.Queries.GetAllCountry;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DistributeSection.VisitorBasePlan.Queries.GetAllCountry;


public class GetAllCountryService: IGetAllCountryService
{
    private IDataBaseContext _context;

    public GetAllCountryService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllCountryDto>> GetAllCountry()
    {
        var resultDto = new ResultDto<List<ResultGetAllCountryDto>>();
        try
        {
            var x  = _context.ProvinceCities
                .Where(x => x.ParentId == null)
                .Select(item => new ResultGetAllCountryDto()
                {
                    CountryId = item.ID,
                    CountryName = item.Name
                }).ToList();
            resultDto.Data = x;
            resultDto.IsSuccess = true;
           resultDto.Message = "true";
        }
        catch (Exception e)
        {
            resultDto.Message = e.Message;
        }
        return resultDto;
    }
}
