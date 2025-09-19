using Accounting.Application.Services.UserSection.Guilds.Queries.ViewGuildsDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Guilds.Queries.ViewGuildsDetails;

public interface IViewGuildsDetailsService
{
    public ResultDto<ResultGuildsForDetailsDto> ViewGuildsDetails(RequestGuildsForDetailsDto Request);
}