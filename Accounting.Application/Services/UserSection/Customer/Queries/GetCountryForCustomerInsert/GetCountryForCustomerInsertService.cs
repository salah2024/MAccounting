using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetCountryForCustomerInsert;

public class GetCountryForCustomerInsertService : IGetCountryForCustomerInsertService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCountryForCustomerInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllCountryForCustomerInsertDto>> GetCountryForCustomerInsert()
    {
        var AllCountry = _context.ProvinceCities
            .Where(x => x.ParentId == null)
            .Select(p => new ResultAllCountryForCustomerInsertDto()
            {
                CountryId = p.ID,
                Name = p.Name,
                Priority = p.Priority,
            }).OrderBy(x => x.Priority).ToList();

        return new ResultDto<List<ResultAllCountryForCustomerInsertDto>>()
        {
            Data = AllCountry,
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly //"The list was returned correctly",
        };
    }
}