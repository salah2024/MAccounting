using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Commands.UpdateGuilds;
using Accounting.Application.Services.UserSection.Guilds.Forms;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.UserSection.Guilds.Commands.UpdateGuilds;

public class UpdateGuildsService : IUpdateGuildsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateGuildsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto UpdateGuilds(UpdateGuildsFrm Request)
    {
        var CurrentGuilds = _context.Guilds.FirstOrDefault(x => x.ID == Request.GuildsId);
        if (CurrentGuilds != null)
        {
            CurrentGuilds.Name = Request.Name;
            CurrentGuilds.Description = Request.Description;
            CurrentGuilds.UpdateDateTime = DateTime.Now;
            _context.SaveChanges();

            string strMessage = "Update was successful";
            return new ResultDto
            {
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}