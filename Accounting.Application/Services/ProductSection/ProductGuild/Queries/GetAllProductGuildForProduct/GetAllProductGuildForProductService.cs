using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductGuild.Queries.GetAllProductGuildForProduct;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductGuild.Queries.GetAllProductGuildForProduct;

public partial class GetAllProductGuildForProductService: IGetAllProductGuildForProductService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllProductGuildForProductService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllProductGuildForProductDto>> GetAllProductGuildForProduct(RequestGetAllProductGuildForProductDto Request)
    {
        try
        {
            var GuildForProduct = _context.ProductGuilds.Include(x=>x.Guild).Where(x => x.ProductId == Request.ProductId)
                .Select(item => new ResultGetAllProductGuildForProductDto
                {
                    GuildId = item.GuildId,
                    GuildName = item.Guild.Name
                }).ToList();
            return new ResultDto<List<ResultGetAllProductGuildForProductDto>>
            {
                IsSuccess = true,
                Data = GuildForProduct,
                ListCount = GuildForProduct.Count,
                Message = "The list was returned correctly"
            };
        }
        catch (Exception e)
        {
            string strMessage = "An error occurred while listing";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = e.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<List<ResultGetAllProductGuildForProductDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = null,
                ListCount = 0
            };
        }
    }
}