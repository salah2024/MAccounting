using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetGuildsWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetGuildsWithId;

public class GetGuildsWithIdService : IGetGuildsWithIdService
{
    private readonly IDataBaseContext _context;
    public GetGuildsWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGuildsDto> GetGuildsWithId(RequestGuildsDto Request)
    {
        var qryGuilds = _context.Guilds.Where(x => x.ID == Request.GuildId)
            .Select(p => new ResultGuildsDto()
            {
                Name = p.Name,
                Description = p.Description,
            }).AsQueryable();
        if (qryGuilds.Count() != 0)
        {
            string strMessage = ConstantKeys.RecordFound; //"The record found";
           
            ResultGuildsDto ResultGuilds = qryGuilds.FirstOrDefault();
            return new ResultDto<ResultGuildsDto>()
            {
                Data = ResultGuilds,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";

            return new ResultDto<ResultGuildsDto>()
            {
                Data = new ResultGuildsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}