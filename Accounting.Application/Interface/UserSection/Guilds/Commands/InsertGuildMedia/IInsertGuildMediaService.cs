using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Application.Services.UserSection.Guilds.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.UserSection.Guilds.Commands.InsertGuildMedia;

public interface IInsertGuildMediaService
{
    ResultDto InsertGuildMedia(NewGuildMediaFrm request);
}
