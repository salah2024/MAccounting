using Accounting.Application.Services.UserSection.Guilds.Commands.DeleteGuildMedia;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.UserSection.Guilds.Commands.DeleteGuildMedia;

public interface IDeleteGuildMediaService
{
    ResultDto DeleteGuildMedia(RequestDeleteGuildMediaDto request);
}
