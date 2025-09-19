using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetBrandsForProductInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Product.Queries.GetBrandsForProductInsert;

public class GetBrandsForProductInsertService: IGetBrandsForProductInsertService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetBrandsForProductInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultBrandsForProductInsertDto>> GetBrandsForProductInsert()
    {
        try
        {
            var Brands = _context.Brands.Select(x => new ResultBrandsForProductInsertDto()
            {
                Id = x.ID,
                Name = x.Name,
                Order = x.Order,
            }).OrderBy(x => x.Order).AsEnumerable().ToList();

            return new ResultDto<List<ResultBrandsForProductInsertDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = Brands,
                ListCount = Brands.Count()
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<List<ResultBrandsForProductInsertDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultBrandsForProductInsertDto>(),
                ListCount = 0
            };
        }
    }
}