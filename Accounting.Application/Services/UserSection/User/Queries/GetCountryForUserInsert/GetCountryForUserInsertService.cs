using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetCountryForUserInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetCountryForUserInsert;

public class GetCountryForUserInsertService: IGetCountryForUserInsertService
{
    private readonly IDataBaseContext _context;
    public GetCountryForUserInsertService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultAllCountryForUserInsertDto>> GetCountryForUserInsert()
    {
        var AllCountry = _context.ProvinceCities
            .Where(x => x.ParentId == null)
            .Select(p => new ResultAllCountryForUserInsertDto()
            {
                CountryId = p.ID,
                Name = p.Name,
                Priority = p.Priority,
            }).OrderBy(x => x.Priority).ToList();

        return new ResultDto<List<ResultAllCountryForUserInsertDto>>()
        {
            Data = AllCountry,
            IsSuccess = true,
            Message = "The list was returned correctly",
        };
    }
}