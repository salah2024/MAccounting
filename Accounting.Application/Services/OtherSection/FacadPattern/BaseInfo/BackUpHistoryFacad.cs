using Accounting.Application.Interface.OtherSection.DBBackUp.Commands.TakeBackUp;
using Accounting.Application.Interface.OtherSection.DBBackUp.Queries.GetAllBackUpWithYear;
using Accounting.Application.Interface.OtherSection.DBBackUp.Queries.GetBackUpYears;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.OtherSection.DBBackUp.Commands.TakeBackUp;
using Accounting.Application.Services.OtherSection.DBBackUp.Queries.GetAllBackUpWithYear;
using Accounting.Application.Services.OtherSection.DBBackUp.Queries.GetBackUpYears;
using Microsoft.Extensions.Configuration;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Microsoft.AspNetCore.Hosting;

namespace Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;

public class BackUpHistoryFacad : IBackUpHistoryFacad
{
    private readonly IDataBaseContext _context;
    private IConfiguration _configuration;
    private IWebHostEnvironment _webHostEnvironment;
    public BackUpHistoryFacad(IDataBaseContext context, IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _configuration = configuration;
        _webHostEnvironment = webHostEnvironment;
    }

    private ITakeBackUpService _takeBackUpService;
    public ITakeBackUpService takeBackUpService
    {
        get
        {
            return _takeBackUpService = _takeBackUpService ?? new TakeBackUpService(_configuration, _context, _webHostEnvironment);
        }
    }

    private IGetBackUpYearsService _getBackUpYearsService;
    public IGetBackUpYearsService getBackUpYearsService
    {
        get
        {
            return _getBackUpYearsService = _getBackUpYearsService ?? new GetBackUpYearsService(_context);
        }
    }

    private IGetAllBackUpWithYearService _getAllBackUpWithYearService;
    public IGetAllBackUpWithYearService getAllBackUpWithYearService
    {
        get
        {
            return _getAllBackUpWithYearService = _getAllBackUpWithYearService ?? new GetAllBackUpWithYearService(_context);
        }
    }
}