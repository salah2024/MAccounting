using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;
using Accounting.Application.Interface.OtherSection.Context;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;

public class GetCircularDataForInsertCircularStepService : IGetCircularDataForInsertCircularStepService
{
    private readonly IDataBaseContext _context;
    private readonly IConfigurationProvider _mapperConfiguration;
    private readonly IDateTimeService _dateTimeService;

    public GetCircularDataForInsertCircularStepService(
        IDataBaseContext context,
        IMapper mapper,
        IDateTimeService dateTimeService)
    {
        _context = context;
        _dateTimeService = dateTimeService;
        _mapperConfiguration = mapper.ConfigurationProvider;
    }

    public Task<ResultGetCircularDataForInsertCircularStepDto?> ExecuteAsync(Guid id)
    {
        var now = _dateTimeService.GetDateTimeNow();
        return _context.Circulars
            .Where(x => x.ID == id 
                        && x.IsActive 
                        && now >= x.FromDate
                        && now <= x.ToDate
                        )
            .ProjectTo<ResultGetCircularDataForInsertCircularStepDto>(_mapperConfiguration)
            .SingleOrDefaultAsync();
    }
}