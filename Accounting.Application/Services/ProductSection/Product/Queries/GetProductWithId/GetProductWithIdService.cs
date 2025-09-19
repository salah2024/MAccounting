using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.ProductSection.Product.Queries.GetProductWithId;

public class GetProductWithIdService: IGetProductWithIdService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetProductWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetProductWithIdDto> GetProductWithId(RequestGetProductWithIdDto request)
    {
        try
        {
            var result = _context.Products
                .Where(p => p.ID == request.ProductId).Select(x =>
                    new ResultGetProductWithIdDto()
                    {
                        CategoryId = x.CategoryId,
                        Name = x.Name,
                        NickName = x.NickName,
                        Code = x.Code,
                        Description = x.Description,
                        BrandId = x.BrandId,
                        lstProductGuilds = x.ProductsGuilds != null ?
                            x.ProductsGuilds.Select(xx => new ProductGuildsForGetProductWithIdDto
                            {
                                GuildId = xx.GuildId,
                                Name = xx.Guild.Name,
                            }).ToList() : null,
                    }).AsQueryable().FirstOrDefault();

            return new ResultDto<ResultGetProductWithIdDto>()
            {
                IsSuccess = true,
                Message = "The record found",
                Data = result
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting record info";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<ResultGetProductWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null
            };
        }
    }
}